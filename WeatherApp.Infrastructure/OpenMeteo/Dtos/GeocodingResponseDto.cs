using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace WeatherApp.Infrastructure.OpenMeteo.Dtos
{
    /// <summary>
    /// Auteur: Félix-Antoine Voyer
    /// Description: Reflet du JSON renvoyé par l'API de geocodage d'Open-Meteo.
    ///              Si aucune ville ne correspond, la propriété ""results" est absente du JSON
    /// Date: 2026-12-18
    /// </summary>
    internal sealed class GeocodingResponseDto
    {
        [JsonPropertyName("results")]
        public List<GeocodingResultDto>? Results { get; set; }
    }

    internal sealed class GeocodingResultDto
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("latitude")]
        public double Latitude { get; set; }

        [JsonPropertyName("longitude")]
        public double Longitude { get; set; }

        [JsonPropertyName("admin1")]
        public string? Region { get; set; }

        [JsonPropertyName("country")]
        public string? Country { get; set; }
    }
}
