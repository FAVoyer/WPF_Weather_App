using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using WeatherApp.Core.Exceptions;
using WeatherApp.Infrastructure.OpenMeteo;
using WeatherApp.Tests.Helpers;

namespace WeatherApp.Tests
{
    /// <summary>
    /// Auteur: Félix-Antoine Voyer
    /// Description: Tests du système de géocodage d'Open-Meteo
    /// Date: 2026-12-18
    /// </summary>
    public class OpenMeteoGeocodingServiceTests
    {
        private const string SampleJson = """
        {
          "results": [
            {
              "id": 6146143,
              "name": "Sherbrooke",
              "latitude": 45.40008,
              "longitude": -71.89908,
              "country_code": "CA",
              "admin1": "Québec",
              "country": "Canada"
            },
            {
              "id": 2147714,
              "name": "Sherbrooke",
              "latitude": -37.8,
              "longitude": 145.3,
              "admin1": "Victoria",
              "country": "Australie"
            }
          ],
          "generationtime_ms": 0.9
        }
        """;

        private static (OpenMeteoGeocodingService Service, StubHttpMessageHandler Handler) 
            CreateService(HttpStatusCode status, string body)
        {
            var handler = new StubHttpMessageHandler(_ => new HttpResponseMessage(status)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            });

            var client = new HttpClient(handler)
            {
                BaseAddress = new Uri("https://geocoding-api.open-meteo.com/")
            };

            return (new OpenMeteoGeocodingService(client), handler);
        }

        [Fact]
        public async Task SearchAsync_MapsResultsToCities()
        {
            var (service, _) = CreateService(HttpStatusCode.OK, SampleJson);

            var cities = await service.SearchAsync("Sherbrooke");

            Assert.Equal(2, cities.Count);
            Assert.Equal("Sherbrooke", cities[0].Name);
            Assert.Equal("Québec", cities[0].Region);
            Assert.Equal("Canada", cities[0].Country);
            Assert.Equal(45.40008, cities[0].Latitude);
            Assert.Equal(-71.89908, cities[0].Longitude);
        }

        [Fact]
        public async Task SearchAsync_ReturnsEmptyList_WhenApiHasNoResults()
        {
            var (service, _) = CreateService(HttpStatusCode.OK, """{ "generationtime_ms": 0.4 }""");

            var cities = await service.SearchAsync("aksheddaksfnkashfa");

            Assert.Empty(cities);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public async Task SearchAsync_ReturnsEmptyList_AndSkipsNetwork_WhenQueryIsBlank(string query)
        {
            var (service, handler) = CreateService(HttpStatusCode.OK, SampleJson);

            var cities = await service.SearchAsync(query);

            Assert.Empty(cities);
            Assert.Equal(0, handler.CallCount);
        }   

        [Fact]
        public async Task SearchAsync_EncodesQueryInURl()
        {
            var (service, handler) = CreateService(HttpStatusCode.OK, SampleJson);

            await service.SearchAsync("Saint-Jérôme");

            var url = handler.LastRequest!.RequestUri!.AbsoluteUri;
            Assert.Contains("name=Saint-J%C3%A9r%C3%B4me", url);
        }

        [Fact]
        public async Task SearchAsync_ThrowsWeatherServiceException_OnServerError()
        {
            var (service, _) = CreateService(HttpStatusCode.InternalServerError, "woopsies");

            await Assert.ThrowsAsync<WeatherServiceException>(() => service.SearchAsync("Montréal"));
        }

        [Fact]
        public async Task SearchAsync_ThrowsWeatherServiceException_OnInvalidJson()
        {
            var (service, _) = CreateService(HttpStatusCode.OK, "ceci n'est pas du JSON");

            await Assert.ThrowsAsync<WeatherServiceException>(() => service.SearchAsync("Montréal"));
        }
    }
}
