using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherApp.Core.Models
{
    /// <summary>
    /// Auteur: Félix-Antoine Voyer
    /// Description: Une ville géolocalisée
    /// Date: 2026-12-18
    /// </summary>
    public record City(
        string Name,
        string? Region,
        string Country,
        double Latitude,
        double Longitude
        );
}
