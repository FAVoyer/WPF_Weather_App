using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherApp.Infrastructure.OpenMeteo;
using Xunit.Abstractions;

namespace WeatherApp.Tests
{
    [Trait("Category", "Integration")]
    public class OpenMeteoGeocodingServiceIntegrationTests
    {
        private readonly ITestOutputHelper _output;

        public OpenMeteoGeocodingServiceIntegrationTests(ITestOutputHelper output)
        {
            _output = output;
        }

        [Fact]
        public async Task SearchAsync_FindSherbrooke_OnRealApi()
        {
            using var client = new HttpClient()
            {
                BaseAddress = new Uri("https://geocoding-api.open-meteo.com/")
            };
            var service = new OpenMeteoGeocodingService(client);

            var cities = await service.SearchAsync("Sherbrooke");

            foreach (var city in cities)
            {
                _output.WriteLine($"{city.Name}, {city.Region}, {city.Country}, {city.Latitude}, {city.Longitude}");
            }

            Assert.Contains(cities, c => Math.Abs(c.Latitude - 45.4) < 1 && Math.Abs(c.Longitude + 71.9) < 1);
        }
    }
}
