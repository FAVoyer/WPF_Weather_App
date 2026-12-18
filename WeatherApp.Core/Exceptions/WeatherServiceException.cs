using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherApp.Core.Exceptions
{
    /// <summary>
    /// Auteur: Félix-Antoine Voyer
    /// Description: Exception levée lorsqu'un service météo ou de géocodage ne peut pas fournir de données
    /// Date: 2026-12-18
    /// </summary>
    public class WeatherServiceException : Exception
    {
        public WeatherServiceException(string message) : base(message) { }

        public WeatherServiceException(string message,  Exception innerException) : base(message, innerException) { }
    }
}
