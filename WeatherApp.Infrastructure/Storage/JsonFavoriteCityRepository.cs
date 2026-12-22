using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading.Tasks;
using WeatherApp.Core.Abstractions;
using WeatherApp.Core.Exceptions;
using WeatherApp.Core.Models;

namespace WeatherApp.Infrastructure.Storage
{
    /// <summary>
    /// Auteur: Félix-Antoine Voyer
    /// Description: Implémentation du storage des favoris dans un fichier JSON
    /// Date: 2026-12-21
    /// </summary>
    public class JsonFavoriteCityRepository : IFavoriteCityRepository
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            // Garde les accents lisibles dans le fichier (é plutôt que \u00E9).
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        private readonly string _filePath;
        private readonly SemaphoreSlim _lock = new(1, 1);

        public JsonFavoriteCityRepository(string filePath)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
            _filePath = filePath;
        }

        public async Task<IReadOnlyList<City>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            await _lock.WaitAsync(cancellationToken);
            try
            {
                return await ReadAsync(cancellationToken);
            }
            finally
            {
                _lock.Release();
            }
        }

        public async Task AddAsync(City city, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(city);

            await _lock.WaitAsync(cancellationToken);
            try
            {
                var cities = (await ReadAsync(cancellationToken)).ToList();
                if (cities.Contains(city))
                {
                    return;
                }

                cities.Add(city);
                await WriteAsync(cities, cancellationToken);
            }
            finally
            {
                _lock.Release();
            }
        }

        public async Task RemoveAsync(City city, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(city);

            await _lock.WaitAsync(cancellationToken);
            try
            {
                var cities = (await ReadAsync(cancellationToken)).ToList();
                if (cities.Remove(city))
                {
                    await WriteAsync(cities, cancellationToken);
                }
            }
            finally
            {
                _lock.Release();
            }
        }

        private async Task<IReadOnlyList<City>> ReadAsync(CancellationToken cancellationToken)
        {
            if (!File.Exists(_filePath))
            {
                return Array.Empty<City>();
            }

            try
            {
                await using var stream = File.OpenRead(_filePath);
                var dtos = await JsonSerializer.DeserializeAsync<List<FavoriteCityDto>>(
                    stream, JsonOptions, cancellationToken);

                return (dtos ?? new List<FavoriteCityDto>())
                    .Select(dto => dto.ToDomain())
                    .OfType<City>()
                    .ToList();
            }
            catch (JsonException)
            {
                // Fichier corrompu : on repart d'une liste vide. Il sera réécrit au prochain ajout.
                return Array.Empty<City>();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new FavoritesStorageException("Impossible de lire les villes favorites.", ex);
            }
        }

        private async Task WriteAsync(IReadOnlyList<City> cities, CancellationToken cancellationToken)
        {
            try
            {
                var directory = Path.GetDirectoryName(_filePath);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                // On écrit dans un fichier temporaire puis on le déplace : si l'application
                // plante en plein milieu, l'ancien fichier reste intact.
                var tempPath = _filePath + ".tmp";
                var dtos = cities.Select(FavoriteCityDto.FromDomain).ToList();

                await using (var stream = File.Create(tempPath))
                {
                    await JsonSerializer.SerializeAsync(stream, dtos, JsonOptions, cancellationToken);
                }

                File.Move(tempPath, _filePath, overwrite: true);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new FavoritesStorageException("Impossible d'enregistrer les villes favorites.", ex);
            }
        }
    }
}
