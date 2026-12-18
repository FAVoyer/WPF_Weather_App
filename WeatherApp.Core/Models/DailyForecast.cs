using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherApp.Core.Models
{
    /// <summary>
    /// Auteur: Félix-Antoine Voyer
    /// Description: Prévision de la journée. Température en Celsius
    /// Date: 2026-12-18
    /// </summary>
    public record DailyForecast(
        DateOnly Date,
        double MinTemperatureCelsius,
        double MaxTemperatureCelsius,
        WeatherCondition Condition
        );
}
