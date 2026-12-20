using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherApp.Core.Models;
using WeatherApp.Infrastructure.OpenMeteo;
using Xunit.Abstractions;

namespace WeatherApp.Tests
{
    /// <summary>
    /// Auteur: Félix-Antoine Voyer
    /// Description: Tests d'intégration pour le OpenMeteoWeatherService
    /// Date: 2026-12-19
    /// </summary>
    [Trait("Category", "Integration")]
    public class OpenMeteoWeatherServiceIntegrationTests
    {
        private readonly ITestOutputHelper _output;

        public OpenMeteoWeatherServiceIntegrationTests(ITestOutputHelper output)
        {
            _output = output;
        }

        [Fact]
        public async Task GetWeatherAsync_ReturnRealWeather_ForSherbrooke()
        {
            using var client = new HttpClient()
            {
                BaseAddress = new Uri("https://api.open-meteo.com/")
            };
            var service = new OpenMeteoWeatherService(client);
            var city = new City("Sherbrooke", "Québec", "Canada", 45.40008, -71.89908);

            var report = await service.GetWeatherAsync(city);

            _output.WriteLine(
                $"Maintenant : {report.Current.TemperatureCelsius} °C, " +
                $"{report.Current.HumidityPercent} % d'humidité, " +
                $"vent {report.Current.WindSpeedKmh} km/h, {report.Current.Condition}"
                );

            foreach(var day in report.Daily)
            {
                _output.WriteLine($"{day.Date:yyyy-MM-dd} : {day.MinTemperatureCelsius} / {day.MaxTemperatureCelsius} °C, {day.Condition}");
            }

            Assert.NotEmpty(report.Daily);
            Assert.InRange(report.Current.TemperatureCelsius, -60, 60);
        }
    }
}
