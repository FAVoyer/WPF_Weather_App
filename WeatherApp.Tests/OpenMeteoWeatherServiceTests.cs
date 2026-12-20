using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using WeatherApp.Core.Exceptions;
using WeatherApp.Core.Models;
using WeatherApp.Infrastructure.OpenMeteo;
using WeatherApp.Tests.Helpers;

namespace WeatherApp.Tests
{
    /// <summary>
    /// Auteur: Félix-Antoine Voyer
    /// Description: Tests pour le OpenMeteoWeatherService
    /// Date: 2026-12-19
    /// </summary>
    public class OpenMeteoWeatherServiceTests
    {
        private static readonly City Sherbrooke = new("Sherbrooke", "Québec", "Canada", 45.40008, -71.89908);

        private const string SampleJson = """
        {
          "current": {
            "time": "2026-12-19T10:00",
            "temperature_2m": -3.1,
            "relative_humidity_2m": 80,
            "wind_speed_10m": 12.5,
            "weather_code": 3
          },
          "daily": {
            "time": ["2026-12-19", "2026-12-20", "2026-12-21"],
            "temperature_2m_max": [-1.0, 0.5, -4.2],
            "temperature_2m_min": [-8.3, -6.0, -10.1],
            "weather_code": [3, 71, 0]
          }
        }
        """;

        private static (OpenMeteoWeatherService Service, StubHttpMessageHandler Handler) CreateService(
        HttpStatusCode status, string body)
        {
            var handler = new StubHttpMessageHandler(_ => new HttpResponseMessage(status)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            });

            var client = new HttpClient(handler)
            {
                BaseAddress = new Uri("https://api.open-meteo.com/")
            };

            return (new OpenMeteoWeatherService(client), handler);
        }

        [Fact]
        public async Task GetWeatherAsync_MapsCurrentWeather()
        {
            var (service, _) = CreateService(HttpStatusCode.OK, SampleJson);

            var report = await service.GetWeatherAsync(Sherbrooke);

            Assert.Equal(-3.1, report.Current.TemperatureCelsius);
            Assert.Equal(80, report.Current.HumidityPercent);
            Assert.Equal(12.5, report.Current.WindSpeedKmh);
            Assert.Equal(WeatherCondition.Cloudy, report.Current.Condition);
        }

        [Fact]
        public async Task GetWeatherAsync_MapsDailyForecasts()
        {
            var (service, _) = CreateService(HttpStatusCode.OK, SampleJson);

            var report = await service.GetWeatherAsync(Sherbrooke);

            Assert.Equal(3, report.Daily.Count);
            Assert.Equal(new DateOnly(2026, 12, 19), report.Daily[0].Date);
            Assert.Equal(-8.3, report.Daily[0].MinTemperatureCelsius);
            Assert.Equal(-1.0, report.Daily[0].MaxTemperatureCelsius);
            Assert.Equal(WeatherCondition.Snow, report.Daily[1].Condition);
            Assert.Equal(WeatherCondition.Clear, report.Daily[2].Condition);
        }

        [Fact]
        public async Task GetWeatherAsync_UsesInvariantCultureForCoordinates()
        {
            var originalCulture = CultureInfo.CurrentCulture;
            CultureInfo.CurrentCulture = new CultureInfo("fr-CA");

            try
            {
                var (service, handler) = CreateService(HttpStatusCode.OK, SampleJson);

                await service.GetWeatherAsync(Sherbrooke);

                var url = handler.LastRequest!.RequestUri!.AbsoluteUri;
                Assert.Contains("latitude=45.40008", url);
                Assert.Contains("longitude=-71.89908", url);
            }
            finally
            {
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        [Fact]
        public async Task GetWeatherAsync_SkipsDaysWithMissingData()
        {
            const string json = """
            {
              "current": { "temperature_2m": 1, "relative_humidity_2m": 50, "wind_speed_10m": 5, "weather_code": 0 },
              "daily": {
                "time": ["2026-12-18", "2026-12-19"],
                "temperature_2m_max": [2.0, null],
                "temperature_2m_min": [-2.0, null],
                "weather_code": [0, null]
              }
            }
            """;
            var (service, _) = CreateService(HttpStatusCode.OK, json);

            var report = await service.GetWeatherAsync(Sherbrooke);

            Assert.Single(report.Daily);
        }

        [Fact]
        public async Task GetWeatherAsync_Throws_WhenCurrentWeatherIsMissing()
        {
            const string json = """{ "daily": { "time": [], "temperature_2m_max": [], "temperature_2m_min": [], "weather_code": [] } }""";
            var (service, _) = CreateService(HttpStatusCode.OK, json);

            await Assert.ThrowsAsync<WeatherServiceException>(() => service.GetWeatherAsync(Sherbrooke));
        }

        [Fact]
        public async Task GetWeatherAsync_Throws_WhenDailyArraysHaveDifferentLengths()
        {
            const string json = """
            {
              "current": { "temperature_2m": 1, "relative_humidity_2m": 50, "wind_speed_10m": 5, "weather_code": 0 },
              "daily": {
                "time": ["2026-12-18", "2026-12-19"],
                "temperature_2m_max": [2.0],
                "temperature_2m_min": [-2.0, -3.0],
                "weather_code": [0, 1]
              }
            }
            """;
            var (service, _) = CreateService(HttpStatusCode.OK, json);

            await Assert.ThrowsAsync<WeatherServiceException>(() => service.GetWeatherAsync(Sherbrooke));
        }

        [Fact]
        public async Task GetWeatherAsync_Throws_OnServerError()
        {
            var (service, _) = CreateService(HttpStatusCode.InternalServerError, "oups");

            await Assert.ThrowsAsync<WeatherServiceException>(() => service.GetWeatherAsync(Sherbrooke));
        }

        [Fact]
        public async Task GetWeatherAsync_Throws_OnInvalidJson()
        {
            var (service, _) = CreateService(HttpStatusCode.OK, "ceci n'est pas du JSON");

            await Assert.ThrowsAsync<WeatherServiceException>(() => service.GetWeatherAsync(Sherbrooke));
        }
    }
}
