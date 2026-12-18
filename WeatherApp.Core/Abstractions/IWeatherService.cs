using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherApp.Core.Models;

namespace WeatherApp.Core.Abstractions
{
    /// <summary>
    /// Auteur: Félix-Antoine Voyer
    /// Description: Récupération de la météo d'une ville
    /// Date: 2026-12-18
    /// </summary>
    public interface IWeatherService
    {
        /// <summary>
        /// Retourne le rapport météo de la ville.
        /// Les unités sont toujours : Celsius, km/h, %.
        /// </summary>
        /// <exception cref="Exceptions.WeatherServiceException">
        /// Si le service est indisponible ou répond de façon invalide.
        /// </exception>
        Task<WeatherReport> GetWeatherAsync(City city, CancellationToken cancellationToken = default);
    }
}
