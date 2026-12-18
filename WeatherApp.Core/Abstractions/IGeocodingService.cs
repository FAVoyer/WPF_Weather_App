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
    /// Description: Recherche de villes par nom
    /// Date: 2026-12-18
    /// </summary>
    public interface IGeocodingService
    {
        /// <summary>
        /// Retourne les villes correspondant à la requête
        /// Retourne une liste vide si rien n'est trouvé
        /// </summary>
        /// <exception cref="Exceptions.WeatherServiceException">
        /// Si le service est indisponible ou répond de façon invalide.
        /// </exception>
        Task<IReadOnlyList<City>> SearchAsync(string query, CancellationToken cancellationToken = default);
    }
}
