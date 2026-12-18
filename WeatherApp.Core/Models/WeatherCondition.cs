using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherApp.Core.Models
{
    /// <summary>
    /// Auteur: Félix-Antoine Voyer
    /// Description: Condition météo générale, indépendante de toute API
    /// Date: 2026-12-18
    /// </summary>
    public enum WeatherCondition
    {
        Unknown,
        Clear,
        PartlyCloudy,
        Cloudy,
        Fog,
        Drizzle,
        Rain,
        Snow,
        Thunderstorm
    }
}
