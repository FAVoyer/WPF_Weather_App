using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using WeatherApp.Core.Models;

namespace WeatherApp.Wpf.Converters
{
    /// <summary>
    /// Auteur: Félix-Antoine Voyer
    /// Description: Convertir les conditions météo en texte
    /// Date: 2026-12-20
    /// </summary>
    public class WeatherConditionToTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not WeatherCondition condition)
                return string.Empty;

            return condition switch
            {
                WeatherCondition.Clear => "Dégagé",
                WeatherCondition.PartlyCloudy => "Partiellement nuageux",
                WeatherCondition.Cloudy => "Nuageux",
                WeatherCondition.Fog => "Brouillard",
                WeatherCondition.Drizzle => "Bruine",
                WeatherCondition.Rain => "Pluie",
                WeatherCondition.Snow => "Neige",
                WeatherCondition.Thunderstorm => "Orage",
                _ => "Inconnu"
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
