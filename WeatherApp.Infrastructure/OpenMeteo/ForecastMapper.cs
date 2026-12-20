using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherApp.Core.Exceptions;
using WeatherApp.Core.Models;
using WeatherApp.Infrastructure.OpenMeteo.Dtos;

namespace WeatherApp.Infrastructure.OpenMeteo
{
    /// <summary>
    /// Auteur: Félix-Antoine Voyer
    /// Description: Map les informations des forecasts
    /// Date: 2026-12-19
    /// </summary>
    internal static class ForecastMapper
    {
        public static WeatherReport ToDomain(ForecastResponseDto? response)
        {
            if (response?.Current is null || response.Daily is null)
                throw new WeatherServiceException("La réponse du service de météo est incomplète");

            return new WeatherReport(MapCurrent(response.Current), MapDaily(response.Daily));
        }

        private static CurrentWeather MapCurrent(CurrentDto dto)
        {
            if (dto.Temperature is null || dto.Humidity is null || dto.WindSpeed is null || dto.WeatherCode is null)
                throw new WeatherServiceException("Les conditions actuelles sont incomplètes");

            return new CurrentWeather(
                dto.Temperature.Value,
                (int)Math.Round(dto.Humidity.Value),
                dto.WindSpeed.Value,
                WmoWeatherCodeMapper.ToCondition(dto.WeatherCode.Value));
        }

        private static IReadOnlyList<DailyForecast> MapDaily(DailyDto dto)
        {
            if (dto.Dates is null || dto.MaxTemperature is null || dto.MinTemperature is null || dto.WeatherCode is null)
                throw new WeatherServiceException("Les prévisions quotidiennes sont incomplètes");

            var count = dto.Dates.Count;
            if (dto.MaxTemperature.Count != count || dto.MinTemperature.Count != count || dto.WeatherCode.Count != count)
                throw new WeatherServiceException("Les prévisions quotidiennes sont incohérentes");

            var forecasts = new List<DailyForecast>(count);

            for (int i = 0; i < count; i++)
            {
                if (dto.MaxTemperature[i] is null || dto.MinTemperature[i] is null || dto.WeatherCode[i] is null)
                    continue;

                if (!DateOnly.TryParseExact(
                        dto.Dates[i], "yyyy-MM-dd", CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out var date))
                    throw new WeatherServiceException($"Date invalide dans les prévisions: {dto.Dates[i]}");

                forecasts.Add(new DailyForecast(
                    date,
                    dto.MinTemperature[i]!.Value,
                    dto.MaxTemperature[i]!.Value,
                    WmoWeatherCodeMapper.ToCondition(dto.WeatherCode[i]!.Value)));
            }

            return forecasts;
        }
    }
}
