using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using WeatherApp.Core.Models;

namespace WeatherApp.Infrastructure.Storage
{
    /// <summary>
    /// Auteur: Félix-Antoine Voyer
    /// Description: Format d'une ville dans le fichier JSON. Distinct du modèle du domaine:
    /// le format du fichier ne doit pas changer si on renomme une propriété de City
    /// Date: 2026-12-21
    /// </summary>
    internal sealed class FavoriteCityDto
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("region")]
        public string? Region { get; set; }

        [JsonPropertyName("country")]
        public string? Country { get; set; }

        [JsonPropertyName("latitude")]
        public double Latitude { get; set; }

        [JsonPropertyName("longitude")]
        public double Longitude { get; set; }

        public static FavoriteCityDto FromDomain(City city) => new()
        {
            Name = city.Name,
            Region = city.Region,
            Country = city.Country,
            Latitude = city.Latitude,
            Longitude = city.Longitude,
        };

        public City? ToDomain() => 
            string.IsNullOrWhiteSpace(Name)
            ? null
            : new City(Name, Region, Country ?? string.Empty, Latitude, Longitude);
    }
}
