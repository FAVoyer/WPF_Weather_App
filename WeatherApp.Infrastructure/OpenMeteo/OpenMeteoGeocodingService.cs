using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using WeatherApp.Core.Abstractions;
using WeatherApp.Core.Exceptions;
using WeatherApp.Core.Models;
using WeatherApp.Infrastructure.OpenMeteo.Dtos;

namespace WeatherApp.Infrastructure.OpenMeteo
{
    /// <summary>
    /// Auteur: Félix-Antoine Voyer
    /// Description: Recherche de villes avec requête http et exceptions
    /// Date: 2026-12-18
    /// </summary>
    public class OpenMeteoGeocodingService : IGeocodingService
    {
        private const int MaxResult = 5;

        private readonly HttpClient _http;

        public OpenMeteoGeocodingService(HttpClient http)
        {
            _http = http;
        }

        public async Task<IReadOnlyList<City>> SearchAsync(string query, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(query))
                return Array.Empty<City>();

            var url = $"v1/search?name={Uri.EscapeDataString(query.Trim())}" +
                      $"&count={MaxResult}&language=fr&format=json";

            try
            {
                var response = await _http.GetFromJsonAsync<GeocodingResponseDto>(url, cancellationToken);
                return GeocodingMapper.ToDomain(response);
            }
            catch (HttpRequestException ex)
            {
                throw new WeatherServiceException("Impossible de contacter le service de recherche de villes", ex);
            }
            catch (JsonException ex)
            {
                throw new WeatherServiceException("La réponse du service de recherche de villes est invalide", ex);
            }
            catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
            {
                throw new WeatherServiceException("le service de recherche de villes a mis trop de temps à répondre", ex);
            }
        }
    }
}
