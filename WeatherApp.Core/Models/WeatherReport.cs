using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherApp.Core.Models
{
    /// <summary>
    /// Auteur: Félix-Antoine Voyer
    /// Description: Rapport complet de la journée: condition actuelles et prévisions
    /// Date: 2026-12-18
    /// </summary>
    public record WeatherReport(
        CurrentWeather Current,
        IReadOnlyList<DailyForecast> Daily
        );
}
