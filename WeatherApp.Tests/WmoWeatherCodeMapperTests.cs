using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherApp.Core.Models;
using WeatherApp.Infrastructure.OpenMeteo;

namespace WeatherApp.Tests
{
    /// <summary>
    /// Auteur: Félix-Antoine Voyer
    /// Description: Tests pour le WmoCodeMapper
    /// Date: 2026-12-19
    /// </summary>
    public class WmoWeatherCodeMapperTests
    {
        [Theory]
        [InlineData(0, WeatherCondition.Clear)]
        [InlineData(1, WeatherCondition.Clear)]
        [InlineData(2, WeatherCondition.PartlyCloudy)]
        [InlineData(3, WeatherCondition.Cloudy)]
        [InlineData(45, WeatherCondition.Fog)]
        [InlineData(48, WeatherCondition.Fog)]
        [InlineData(53, WeatherCondition.Drizzle)]
        [InlineData(57, WeatherCondition.Drizzle)]
        [InlineData(61, WeatherCondition.Rain)]
        [InlineData(67, WeatherCondition.Rain)]
        [InlineData(71, WeatherCondition.Snow)]
        [InlineData(77, WeatherCondition.Snow)]
        [InlineData(81, WeatherCondition.Rain)]
        [InlineData(86, WeatherCondition.Snow)]
        [InlineData(95, WeatherCondition.Thunderstorm)]
        [InlineData(99, WeatherCondition.Thunderstorm)]
        public void ToCondition_MapsKnownCodes(int code, WeatherCondition expected)
        {
            Assert.Equal(expected, WmoWeatherCodeMapper.ToCondition(code));
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(4)]
        [InlineData(1234)]
        public void ToCondition_ReturnsUnknown_ForUnrecognizedCodes(int code)
        {
            Assert.Equal(WeatherCondition.Unknown, WmoWeatherCodeMapper.ToCondition(code));
        }
    }
}
