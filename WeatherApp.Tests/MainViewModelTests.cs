using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherApp.Core.Abstractions;
using WeatherApp.Core.Exceptions;
using WeatherApp.Core.Models;
using WeatherApp.Wpf.ViewModels;

namespace WeatherApp.Tests
{
    /// <summary>
    /// Auteur: Félix-Antoine Voyer
    /// Description: Tests pour le main view model
    /// Date: 2026-12-21
    /// </summary>
    public class MainViewModelTests
    {
        private static readonly City Sherbrooke =
        new("Sherbrooke", "Québec", "Canada", 45.40008, -71.89908);

        private static readonly WeatherReport SampleReport = new(
            new CurrentWeather(-3.1, 80, 12.5, WeatherCondition.Cloudy),
            new[] { new DailyForecast(new DateOnly(2026, 12, 19), -8.3, -1.0, WeatherCondition.Cloudy) });

        private readonly Mock<IGeocodingService> _geocoding = new();
        private readonly Mock<IWeatherService> _weather = new();
        private readonly Mock<IFavoriteCityRepository> _favorites = new();

        public MainViewModelTests()
        {
            // Par défaut : aucun favori enregistré.
            // Sans cette configuration, un Mock « souple » renverrait null pour la Task
            // et InitializeAsync planterait.
            _favorites
                .Setup(f => f.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync((IReadOnlyList<City>)Array.Empty<City>());
        }

        private MainViewModel CreateViewModel() => new(_geocoding.Object, _weather.Object, _favorites.Object);

        private void SetupGeocoding(params City[] cities) =>
            _geocoding
                .Setup(g => g.SearchAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((IReadOnlyList<City>)cities);

        private void SetupWeather(WeatherReport report) =>
            _weather
                .Setup(w => w.GetWeatherAsync(It.IsAny<City>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(report);

        [Fact]
        public async Task Search_SetsReportAndCity_WhenEverythingSucceeds()
        {
            SetupGeocoding(Sherbrooke);
            SetupWeather(SampleReport);
            var vm = CreateViewModel();
            vm.SearchText = "Sherbrooke";

            await vm.SearchCommand.ExecuteAsync(null);

            Assert.Equal(Sherbrooke, vm.SelectedCity);
            Assert.Equal(SampleReport, vm.Report);
            Assert.True(vm.HasReport);
            Assert.False(vm.HasError);
            Assert.False(vm.IsLoading);
        }

        [Fact]
        public async Task Search_ShowsError_AndSkipsWeatherCall_WhenNoCityFound()
        {
            SetupGeocoding(); // aucune ville
            var vm = CreateViewModel();
            vm.SearchText = "zzzzzz";

            await vm.SearchCommand.ExecuteAsync(null);

            Assert.True(vm.HasError);
            Assert.Contains("zzzzzz", vm.ErrorMessage);
            Assert.False(vm.HasReport);
            _weather.Verify(
                w => w.GetWeatherAsync(It.IsAny<City>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task Search_ShowsServiceMessage_WhenGeocodingFails()
        {
            _geocoding
                .Setup(g => g.SearchAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new WeatherServiceException("Réseau indisponible."));
            var vm = CreateViewModel();
            vm.SearchText = "Sherbrooke";

            await vm.SearchCommand.ExecuteAsync(null);

            Assert.Equal("Réseau indisponible.", vm.ErrorMessage);
            Assert.False(vm.HasReport);
            Assert.False(vm.IsLoading);
        }

        [Fact]
        public async Task Search_ShowsServiceMessage_WhenWeatherFails()
        {
            SetupGeocoding(Sherbrooke);
            _weather
                .Setup(w => w.GetWeatherAsync(It.IsAny<City>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new WeatherServiceException("Service météo indisponible."));
            var vm = CreateViewModel();
            vm.SearchText = "Sherbrooke";

            await vm.SearchCommand.ExecuteAsync(null);

            Assert.Equal("Service météo indisponible.", vm.ErrorMessage);
            Assert.False(vm.HasReport);
            Assert.False(vm.IsLoading);
        }

        [Fact]
        public async Task Search_ClearsPreviousReport_WhenNextSearchFails()
        {
            SetupGeocoding(Sherbrooke);
            SetupWeather(SampleReport);
            var vm = CreateViewModel();
            vm.SearchText = "Sherbrooke";
            await vm.SearchCommand.ExecuteAsync(null);
            Assert.True(vm.HasReport);

            // Deuxième recherche : le service météo échoue. L'ancien rapport ne doit pas rester affiché.
            _weather
                .Setup(w => w.GetWeatherAsync(It.IsAny<City>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new WeatherServiceException("Panne."));
            await vm.SearchCommand.ExecuteAsync(null);

            Assert.False(vm.HasReport);
            Assert.Null(vm.SelectedCity);
            Assert.True(vm.HasError);
        }

        [Fact]
        public async Task Search_ClearsPreviousError_OnNewSuccessfulSearch()
        {
            SetupGeocoding(); // première recherche : aucune ville
            var vm = CreateViewModel();
            vm.SearchText = "zzzzzz";
            await vm.SearchCommand.ExecuteAsync(null);
            Assert.True(vm.HasError);

            SetupGeocoding(Sherbrooke);
            SetupWeather(SampleReport);
            vm.SearchText = "Sherbrooke";
            await vm.SearchCommand.ExecuteAsync(null);

            Assert.False(vm.HasError);
            Assert.True(vm.HasReport);
        }

        [Fact]
        public async Task Search_SetsIsLoading_WhileRequestIsInProgress()
        {
            var pending = new TaskCompletionSource<IReadOnlyList<City>>();
            _geocoding
                .Setup(g => g.SearchAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .Returns(pending.Task);
            var vm = CreateViewModel();
            vm.SearchText = "Sherbrooke";

            var searchTask = vm.SearchCommand.ExecuteAsync(null);

            Assert.True(vm.IsLoading);          // la requête est « en vol »

            pending.SetResult(Array.Empty<City>());
            await searchTask;

            Assert.False(vm.IsLoading);         // terminée
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void SearchCommand_CannotExecute_WhenSearchTextIsBlank(string text)
        {
            var vm = CreateViewModel();

            vm.SearchText = text;

            Assert.False(vm.SearchCommand.CanExecute(null));
        }

        [Fact]
        public void SearchCommand_CanExecute_WhenSearchTextIsFilled()
        {
            var vm = CreateViewModel();

            vm.SearchText = "Sherbrooke";

            Assert.True(vm.SearchCommand.CanExecute(null));
        }

        [Fact]
        public async Task Search_RaisesPropertyChanged_ForDerivedProperties()
        {
            SetupGeocoding(Sherbrooke);
            SetupWeather(SampleReport);
            var vm = CreateViewModel();
            vm.SearchText = "Sherbrooke";
            var changed = new List<string?>();
            vm.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

            await vm.SearchCommand.ExecuteAsync(null);

            Assert.Contains(nameof(MainViewModel.HasReport), changed);
            Assert.Contains(nameof(MainViewModel.CityDisplayName), changed);
        }

        [Fact]
        public void CityDisplayName_SkipsMissingRegion()
        {
            var vm = CreateViewModel();

            vm.SelectedCity = new City("Paris", null, "France", 48.85, 2.35);

            Assert.Equal("Paris, France", vm.CityDisplayName);
        }

        [Fact]
        public void CityDisplayName_IsEmpty_WhenNoCitySelected()
        {
            var vm = CreateViewModel();

            Assert.Equal(string.Empty, vm.CityDisplayName);
        }

        // ---------- Favoris ----------

        [Fact]
        public async Task InitializeAsync_LoadsSavedFavorites()
        {
            _favorites
                .Setup(f => f.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync((IReadOnlyList<City>)new[] { Sherbrooke });
            var vm = CreateViewModel();

            await vm.InitializeAsync();

            Assert.Equal(new[] { Sherbrooke }, vm.Favorites);
            Assert.True(vm.HasFavorites);
        }

        [Fact]
        public async Task InitializeAsync_ShowsError_WhenStorageFails()
        {
            _favorites
                .Setup(f => f.GetAllAsync(It.IsAny<CancellationToken>()))
                .ThrowsAsync(new FavoritesStorageException("Lecture impossible."));
            var vm = CreateViewModel();

            await vm.InitializeAsync();

            Assert.Equal("Lecture impossible.", vm.ErrorMessage);
            Assert.Empty(vm.Favorites);
        }

        [Fact]
        public async Task ToggleFavorite_AddsCity_WhenNotYetFavorite()
        {
            SetupGeocoding(Sherbrooke);
            SetupWeather(SampleReport);
            var vm = CreateViewModel();
            vm.SearchText = "Sherbrooke";
            await vm.SearchCommand.ExecuteAsync(null);

            await vm.ToggleFavoriteCommand.ExecuteAsync(null);

            Assert.Contains(Sherbrooke, vm.Favorites);
            Assert.True(vm.IsSelectedCityFavorite);
            _favorites.Verify(f => f.AddAsync(Sherbrooke, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task ToggleFavorite_RemovesCity_WhenAlreadyFavorite()
        {
            SetupGeocoding(Sherbrooke);
            SetupWeather(SampleReport);
            var vm = CreateViewModel();
            vm.SearchText = "Sherbrooke";
            await vm.SearchCommand.ExecuteAsync(null);
            await vm.ToggleFavoriteCommand.ExecuteAsync(null);   // ajoute

            await vm.ToggleFavoriteCommand.ExecuteAsync(null);   // retire

            Assert.DoesNotContain(Sherbrooke, vm.Favorites);
            Assert.False(vm.IsSelectedCityFavorite);
            _favorites.Verify(f => f.RemoveAsync(Sherbrooke, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task ToggleFavorite_ShowsError_AndLeavesListUnchanged_WhenStorageFails()
        {
            SetupGeocoding(Sherbrooke);
            SetupWeather(SampleReport);
            _favorites
                .Setup(f => f.AddAsync(It.IsAny<City>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new FavoritesStorageException("Écriture impossible."));
            var vm = CreateViewModel();
            vm.SearchText = "Sherbrooke";
            await vm.SearchCommand.ExecuteAsync(null);

            await vm.ToggleFavoriteCommand.ExecuteAsync(null);

            Assert.Equal("Écriture impossible.", vm.ErrorMessage);
            Assert.Empty(vm.Favorites);
        }

        [Fact]
        public void ToggleFavoriteCommand_CannotExecute_WhenNoCityIsSelected()
        {
            var vm = CreateViewModel();

            Assert.False(vm.ToggleFavoriteCommand.CanExecute(null));
        }

        [Fact]
        public async Task SelectFavorite_LoadsWeather_WithoutCallingGeocoding()
        {
            SetupWeather(SampleReport);
            var vm = CreateViewModel();

            await vm.SelectFavoriteCommand.ExecuteAsync(Sherbrooke);

            Assert.Equal(Sherbrooke, vm.SelectedCity);
            Assert.Equal(SampleReport, vm.Report);
            _geocoding.Verify(
                g => g.SearchAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task RemoveFavorite_RemovesFromListAndRepository()
        {
            _favorites
                .Setup(f => f.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync((IReadOnlyList<City>)new[] { Sherbrooke });
            var vm = CreateViewModel();
            await vm.InitializeAsync();

            await vm.RemoveFavoriteCommand.ExecuteAsync(Sherbrooke);

            Assert.Empty(vm.Favorites);
            _favorites.Verify(f => f.RemoveAsync(Sherbrooke, It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}