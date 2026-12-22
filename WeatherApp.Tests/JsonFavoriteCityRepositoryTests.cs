using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherApp.Core.Exceptions;
using WeatherApp.Core.Models;
using WeatherApp.Infrastructure.Storage;

namespace WeatherApp.Tests
{
    /// <summary>
    /// Auteur: Félix-Antoine Voyer
    /// Description: Tests de la fonctionnalité de favoris
    /// Date: 2026-12-21
    /// </summary>
    public class JsonFavoriteCityRepositoryTests : IDisposable
    {
        private static readonly City Sherbrooke = new("Sherbrooke", "Québec", "Canada", 45.40008, -71.89908);
        private static readonly City Paris = new("Paris", null, "France", 48.85341, 2.3488);

        // Chaque test utilise son propre dossier temporaire, supprimé à la fin.
        private readonly string _directory =
            Path.Combine(Path.GetTempPath(), "WeatherAppTests_" + Guid.NewGuid());

        private string FilePath => Path.Combine(_directory, "favorites.json");

        private JsonFavoriteCityRepository CreateRepository() => new(FilePath);

        public void Dispose()
        {
            if (Directory.Exists(_directory))
            {
                Directory.Delete(_directory, recursive: true);
            }
        }

        [Fact]
        public async Task GetAllAsync_ReturnsEmptyList_WhenFileDoesNotExist()
        {
            var repository = CreateRepository();

            var favorites = await repository.GetAllAsync();

            Assert.Empty(favorites);
        }

        [Fact]
        public async Task AddAsync_CreatesDirectoryAndPersistsCity()
        {
            var repository = CreateRepository();

            await repository.AddAsync(Sherbrooke);

            Assert.True(File.Exists(FilePath));
            Assert.Equal(new[] { Sherbrooke }, await repository.GetAllAsync());
        }

        [Fact]
        public async Task AddAsync_KeepsInsertionOrder()
        {
            var repository = CreateRepository();

            await repository.AddAsync(Sherbrooke);
            await repository.AddAsync(Paris);

            Assert.Equal(new[] { Sherbrooke, Paris }, await repository.GetAllAsync());
        }

        [Fact]
        public async Task AddAsync_DoesNotCreateDuplicates()
        {
            var repository = CreateRepository();

            await repository.AddAsync(Sherbrooke);
            await repository.AddAsync(Sherbrooke);

            Assert.Single(await repository.GetAllAsync());
        }

        [Fact]
        public async Task RemoveAsync_RemovesTheCity()
        {
            var repository = CreateRepository();
            await repository.AddAsync(Sherbrooke);
            await repository.AddAsync(Paris);

            await repository.RemoveAsync(Sherbrooke);

            Assert.Equal(new[] { Paris }, await repository.GetAllAsync());
        }

        [Fact]
        public async Task RemoveAsync_DoesNothing_WhenCityIsNotFavorite()
        {
            var repository = CreateRepository();
            await repository.AddAsync(Sherbrooke);

            await repository.RemoveAsync(Paris);

            Assert.Equal(new[] { Sherbrooke }, await repository.GetAllAsync());
        }

        [Fact]
        public async Task Favorites_SurviveAcrossRepositoryInstances()
        {
            await CreateRepository().AddAsync(Sherbrooke);

            // Une nouvelle instance simule un redémarrage de l'application.
            var favorites = await CreateRepository().GetAllAsync();

            Assert.Equal(new[] { Sherbrooke }, favorites);
        }

        [Fact]
        public async Task Favorites_PreserveAccentsAndNullRegion()
        {
            var repository = CreateRepository();
            var city = new City("Saint-Jérôme", null, "Canada", 45.78, -74.0);

            await repository.AddAsync(city);

            var loaded = Assert.Single(await CreateRepository().GetAllAsync());
            Assert.Equal(city, loaded);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsEmptyList_WhenFileIsCorrupted()
        {
            Directory.CreateDirectory(_directory);
            await File.WriteAllTextAsync(FilePath, "ceci n'est pas du JSON");
            var repository = CreateRepository();

            var favorites = await repository.GetAllAsync();

            Assert.Empty(favorites);
        }

        [Fact]
        public async Task AddAsync_RecoversFromCorruptedFile()
        {
            Directory.CreateDirectory(_directory);
            await File.WriteAllTextAsync(FilePath, "ceci n'est pas du JSON");
            var repository = CreateRepository();

            await repository.AddAsync(Sherbrooke);

            Assert.Equal(new[] { Sherbrooke }, await repository.GetAllAsync());
        }

        [Fact]
        public async Task AddAsync_ThrowsFavoritesStorageException_WhenPathIsInvalid()
        {
            // Un fichier occupe l'emplacement du dossier parent : impossible d'y écrire.
            Directory.CreateDirectory(_directory);
            var blocker = Path.Combine(_directory, "blocker");
            await File.WriteAllTextAsync(blocker, "je suis un fichier");
            var repository = new JsonFavoriteCityRepository(Path.Combine(blocker, "favorites.json"));

            await Assert.ThrowsAsync<FavoritesStorageException>(() => repository.AddAsync(Sherbrooke));
        }

        [Fact]
        public async Task ConcurrentAdds_DoNotLoseData()
        {
            var repository = CreateRepository();

            await Task.WhenAll(Enumerable.Range(0, 10).Select(i =>
                repository.AddAsync(new City($"Ville{i}", null, "Pays", i, i))));

            Assert.Equal(10, (await repository.GetAllAsync()).Count);
        }
    }
}
