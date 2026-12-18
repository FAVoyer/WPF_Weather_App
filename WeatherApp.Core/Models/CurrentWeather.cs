using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherApp.Core.Models
{
    /// <summary>
    /// Auteur: Félix-Antoine Voyer
    /// Description: Conditions météo actuelles
    /// Unitées: température en Celcius, vent en km/h, humidité en %
    /// Date: 2026-12-18
    /// </summary>
    public record CurrentWeather(
        double TemperatureCelsius,
        int HumidityPercent,
        double WindSpeedKmh,
        WeatherCondition Condition
        );
}
