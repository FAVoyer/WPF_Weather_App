using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherApp.Core.Abstractions;
using WeatherApp.Core.Exceptions;
using WeatherApp.Core.Models;

namespace WeatherApp.Wpf.ViewModels
{
    /// <summary>
    /// Auteur: Félix-Antoine Voyer
    /// Description: Main ViewModel
    /// Date: 2026-12-20
    /// </summary>
    public partial class MainViewModel : ObservableObject
    {
        private readonly IGeocodingService _geocoding;
        private readonly IWeatherService _weather;

        public MainViewModel(IGeocodingService geocoding, IWeatherService weather)
        {
            _geocoding = geocoding;
            _weather = weather;
        }

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(SearchCommand))]
        private string _searchText = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CityDisplayName))]
        private City? _selectedCity;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasReport))]
        private WeatherReport? _report;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasError))]
        private string? _errorMessage;

        [ObservableProperty]
        private bool _isLoading;

        public bool HasReport => Report is not null;

        public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

        public string CityDisplayName => SelectedCity is null
            ? string.Empty
            : string.Join(", ", new[] { SelectedCity.Name, SelectedCity.Region, SelectedCity.Country }
                .Where(part => !string.IsNullOrWhiteSpace(part)));

        private bool CanSearch() => !string.IsNullOrWhiteSpace(SearchText);

        [RelayCommand(CanExecute = nameof(CanSearch))]
        private async Task SearchAsync()
        {
            IsLoading = true;
            ErrorMessage = null;

            try
            {
                var cities = await _geocoding.SearchAsync(SearchText);

                if (cities.Count == 0)
                {
                    Report = null;
                    SelectedCity = null;
                    ErrorMessage = $"Aucune ville trouvée pour « {SearchText.Trim()} ».";
                    return;
                }

                // Pour l'instant on prend le premier résultat. On ajoutera un choix plus tard.
                var city = cities[0];
                var report = await _weather.GetWeatherAsync(city);

                SelectedCity = city;
                Report = report;
            }
            catch (WeatherServiceException ex)
            {
                Report = null;
                SelectedCity = null;
                ErrorMessage = ex.Message;
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
