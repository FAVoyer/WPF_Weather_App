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
    /// Description: Intégration du service d'Open-Meteo
    /// Date: 2026-12-19
    /// </summary>
    public class OpenMeteoWeatherService : IWeatherService
    {
        private readonly HttpClient _http;

        public OpenMeteoWeatherService(HttpClient http)
        {
            _http = http;
        }


        public async Task<WeatherReport> GetWeatherAsync(City city, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(city);

            // FormattableString.Invariant : sans lui, une culture française écrirait
            // "45,4" avec une virgule et l'URL serait invalide.
            var url = FormattableString.Invariant(
                $"v1/forecast?latitude={city.Latitude}&longitude={city.Longitude}&current=temperature_2m,relative_humidity_2m,wind_speed_10m,weather_code&daily=temperature_2m_max,temperature_2m_min,weather_code&temperature_unit=celsius&wind_speed_unit=kmh&timezone=auto");

            try
            {
                var response = await _http.GetFromJsonAsync<ForecastResponseDto>(url, cancellationToken);
                return ForecastMapper.ToDomain(response);
            }
            catch (HttpRequestException ex)
            {
                throw new WeatherServiceException("Impossible de contacter le service météo", ex);
            }
            catch (JsonException ex)
            {
                throw new WeatherServiceException("La réponse du service météo est invalie", ex);
            }
            catch (TaskCanceledException ex)
            {
                throw new WeatherServiceException("Le service météo a mis trop de temps à répondre", ex);
            }
        }
    }
}
