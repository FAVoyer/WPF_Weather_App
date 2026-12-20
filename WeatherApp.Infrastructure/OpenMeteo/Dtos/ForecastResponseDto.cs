using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using WeatherApp.Core.Models;

namespace WeatherApp.Infrastructure.OpenMeteo.Dtos
{
    /// <summary>
    /// Auteur: Félix-Antoine Voyer
    /// Description: Reflet du Json renvoyé par l'Api de prévisions d'Open-Meteo
    /// Date: 2026-12-19
    /// </summary>
    internal sealed class ForecastResponseDto
    {
        [JsonPropertyName("current")]
        public CurrentDto? Current { get; set; }
        public DailyDto? Daily { get; set; }
    }

    internal sealed class CurrentDto
    {
        [JsonPropertyName("temperature_2m")]
        public double? Temperature { get; set; }

        [JsonPropertyName("relative_humidity_2m")]
        public double? Humidity { get; set; }

        [JsonPropertyName("wind_speed_10m")]
        public double? WindSpeed { get; set; }

        [JsonPropertyName("weather_code")]
        public int? WeatherCode { get; set; }
    }

    internal sealed class DailyDto
    {
        [JsonPropertyName("time")]
        public List<string>? Dates { get; set; }

        [JsonPropertyName("temperature_2m_max")]
        public List<double?>? MaxTemperature { get; set; }

        [JsonPropertyName("temperature_2m_min")]
        public List<double?>? MinTemperature { get; set; }

        [JsonPropertyName("weather_code")]
        public List<int?>? WeatherCode { get; set;}
    }
}
