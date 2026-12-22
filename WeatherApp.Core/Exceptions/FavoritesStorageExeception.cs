using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherApp.Core.Exceptions
{
    /// <summary>
    /// Auteur: Félix-Antoine Voyer
    /// Description: Levée lorsque les villes favorites ne peuvent pas êtres lues ou enregistrées
    /// Date: 2026-12-21
    /// </summary>
    public class FavoritesStorageException : Exception
    {
        public FavoritesStorageException(string message) : base(message) { }

        public FavoritesStorageException(string message, Exception innerException) : base(message, innerException) { }
    }
}
