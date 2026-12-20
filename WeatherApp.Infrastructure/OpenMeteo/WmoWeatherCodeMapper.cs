using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherApp.Core.Models;

namespace WeatherApp.Infrastructure.OpenMeteo
{
    /// <summary>
    /// Auteur: Félix-Antoine Voyer
    /// Description: Traduit les codes météo WOM utilisés par Open-Meteo vers l'enum du domaine
    /// Date: 2026-12-19
    /// </summary>
    internal static class WmoWeatherCodeMapper
    {
        public static WeatherCondition ToCondition(int wmoCode) => wmoCode switch
        {
            0 or 1 => WeatherCondition.Clear,
            2 => WeatherCondition.PartlyCloudy,
            3 => WeatherCondition.Cloudy,
            45 or 48 => WeatherCondition.Fog,
            >= 51 and <= 57 => WeatherCondition.Drizzle,
            >= 61 and <= 67 => WeatherCondition.Rain,
            >= 71 and <= 77 => WeatherCondition.Snow,
            >= 80 and <= 82 => WeatherCondition.Rain,
            85 or 86 => WeatherCondition.Snow,
            >= 95 and <= 99 => WeatherCondition.Thunderstorm,
            _ => WeatherCondition.Unknown
        };
    }
}
