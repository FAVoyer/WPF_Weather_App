using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
        private readonly IFavoriteCityRepository _favoritesRepository;

        public MainViewModel(
            IGeocodingService geocoding,
            IWeatherService weather,
            IFavoriteCityRepository favoritesRepository)
        {
            _geocoding = geocoding;
            _weather = weather;
            _favoritesRepository = favoritesRepository;

            Favorites.CollectionChanged += (_, _) =>
            {
                OnPropertyChanged(nameof(HasFavorites));
                OnPropertyChanged(nameof(IsSelectedCityFavorite));
            };
        }

        public ObservableCollection<City> Favorites { get; } = new();

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(SearchCommand))]
        private string _searchText = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CityDisplayName))]
        [NotifyPropertyChangedFor(nameof(IsSelectedCityFavorite))]
        [NotifyCanExecuteChangedFor(nameof(ToggleFavoriteCommand))]
        private City? _selectedCity;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasReport))]
        private WeatherReport? _report;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasError))]
        private string? _errorMessage;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(SearchCommand))]
        [NotifyCanExecuteChangedFor(nameof(SelectFavoriteCommand))]
        [NotifyCanExecuteChangedFor(nameof(ToggleFavoriteCommand))]
        private bool _isLoading;

        public bool HasReport => Report is not null;

        public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

        public bool HasFavorites => Favorites.Count > 0;

        public bool IsSelectedCityFavorite => SelectedCity is not null && Favorites.Contains(SelectedCity);

        public string CityDisplayName => SelectedCity is null
            ? string.Empty
            : string.Join(", ", new[] { SelectedCity.Name, SelectedCity.Region, SelectedCity.Country }
                .Where(part => !string.IsNullOrWhiteSpace(part)));

        /// <summary>
        /// À appeler une fois au démarrage : charge les favoris enregistrés.
        /// </summary>
        public async Task InitializeAsync()
        {
            try
            {
                var favorites = await _favoritesRepository.GetAllAsync();

                Favorites.Clear();
                foreach (var city in favorites)
                {
                    Favorites.Add(city);
                }
            }
            catch (FavoritesStorageException ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        private bool CanSearch() => !IsLoading && !string.IsNullOrWhiteSpace(SearchText);

        [RelayCommand(CanExecute = nameof(CanSearch))]
        private async Task SearchAsync()
        {
            await RunWithLoadingAsync(async () =>
            {
                var cities = await _geocoding.SearchAsync(SearchText);

                if (cities.Count == 0)
                {
                    Report = null;
                    SelectedCity = null;
                    ErrorMessage = $"Aucune ville trouvée pour « {SearchText.Trim()} ».";
                    return;
                }

                // Pour l'instant on prend le premier résultat.
                await LoadWeatherAsync(cities[0]);
            });
        }

        private bool CanSelectFavorite(City? city) => !IsLoading && city is not null;

        [RelayCommand(CanExecute = nameof(CanSelectFavorite))]
        private async Task SelectFavoriteAsync(City? city)
        {
            if (city is null)
            {
                return;
            }

            await RunWithLoadingAsync(() => LoadWeatherAsync(city));
        }

        private bool CanToggleFavorite() => SelectedCity is not null && !IsLoading;

        [RelayCommand(CanExecute = nameof(CanToggleFavorite))]
        private async Task ToggleFavoriteAsync()
        {
            if (SelectedCity is not { } city)
            {
                return;
            }

            try
            {
                if (Favorites.Contains(city))
                {
                    await _favoritesRepository.RemoveAsync(city);
                    Favorites.Remove(city);
                }
                else
                {
                    await _favoritesRepository.AddAsync(city);
                    Favorites.Add(city);
                }
            }
            catch (FavoritesStorageException ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        [RelayCommand]
        private async Task RemoveFavoriteAsync(City? city)
        {
            if (city is null)
            {
                return;
            }

            try
            {
                await _favoritesRepository.RemoveAsync(city);
                Favorites.Remove(city);
            }
            catch (FavoritesStorageException ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        private async Task LoadWeatherAsync(City city)
        {
            var report = await _weather.GetWeatherAsync(city);

            SelectedCity = city;
            Report = report;
        }

        /// <summary>
        /// Gère l'indicateur de chargement et la traduction des erreurs météo en message,
        /// pour toutes les actions qui appellent les services en ligne.
        /// </summary>
        private async Task RunWithLoadingAsync(Func<Task> action)
        {
            IsLoading = true;
            ErrorMessage = null;

            try
            {
                await action();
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
