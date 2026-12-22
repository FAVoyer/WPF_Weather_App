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
    /// Description: Persistence des villes favorites de l'utilisateur
    /// Date: 2026-12-21
    /// </summary>
    public interface IFavoriteCityRepository
    {
        /// <summary>
        /// Retourne tous les favoris, dans l'ordre d'ajout.
        /// Retourne une liste vide s'il n'y en a aucun.
        /// </summary>
        /// <exception cref="Exceptions.FavoritesStorageException">Si le stockage est inaccessible.</exception>
        Task<IReadOnlyList<City>> GetAllAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Ajoute une ville aux favoris. Sans effet si elle y est déjà.
        /// </summary>
        /// <exception cref="Exceptions.FavoritesStorageException">Si le stockage est inaccessible.</exception>
        Task AddAsync(City city, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retire une ville des favoris. Sans effet si elle n'y est pas.
        /// </summary>
        /// <exception cref="Exceptions.FavoritesStorageException">Si le stockage est inaccessible.</exception>
        Task RemoveAsync(City city, CancellationToken cancellationToken = default);
    }
}
