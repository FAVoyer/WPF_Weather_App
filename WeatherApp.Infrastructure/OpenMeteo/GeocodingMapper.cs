using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherApp.Core.Models;
using WeatherApp.Infrastructure.OpenMeteo.Dtos;

namespace WeatherApp.Infrastructure.OpenMeteo
{
    /// <summary>
    /// Auteur: Félix-Antoine Voyer
    /// Description: Retourne une reponse contenant les informations de la ville
    /// Date: 2026-12-18
    /// </summary>
    internal static class GeocodingMapper
    {
        public static IReadOnlyList<City> ToDomain(GeocodingResponseDto? response)
        {
            if(response?.Results is null)
                return Array.Empty<City>();

            return response.Results
                .Where(r => !string.IsNullOrEmpty(r.Name))
                .Select(r => new City(
                    r.Name!,
                    r.Region,
                    r.Country ?? string.Empty,
                    r.Latitude,
                    r.Longitude
                    ))
                .ToList();
        }
    }
}
