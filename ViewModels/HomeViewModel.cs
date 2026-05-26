using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using ZomatoClone.Commands;
using ZomatoClone.Models;
using ZomatoClone.Services;

namespace ZomatoClone.ViewModels
{
    /// <summary>
    /// Manages the dashboard data and actions, implementing real-time name searches 
    /// and food category filter selectors.
    /// </summary>
    public class HomeViewModel : ViewModelBase
    {
        private readonly INavigationService _navigationService;
        private readonly IDataService _dataService;
        private readonly List<Restaurant> _allRestaurants;

        // Observable list to which the UI binds Card lists
        public ObservableCollection<Restaurant> FilteredRestaurants { get; }

        private string _searchQuery;
        public string SearchQuery
        {
            get => _searchQuery;
            set
            {
                if (SetProperty(ref _searchQuery, value))
                {
                    ApplyFilters();
                }
            }
        }

        private string _selectedCategory = "All";
        public string SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                if (SetProperty(ref _selectedCategory, value))
                {
                    ApplyFilters();
                }
            }
        }

        private Restaurant _selectedRestaurant;
        public Restaurant SelectedRestaurant
        {
            get => _selectedRestaurant;
            set
            {
                if (SetProperty(ref _selectedRestaurant, value) && value != null)
                {
                    // Transition navigation to detail page passing the selected restaurant
                    _navigationService.NavigateTo<RestaurantDetailsViewModel>(value);
                }
            }
        }

        // Available categories to display as filter chips in the top of the dashboard
        public List<string> Categories { get; } = new List<string> { "All", "Pizza", "Burgers", "Indian", "Desserts", "Asian" };

        public ICommand SelectCategoryCommand { get; }
        public ICommand ViewDetailsCommand { get; }

        public HomeViewModel(INavigationService navigationService, IDataService dataService)
        {
            _navigationService = navigationService ?? throw new ArgumentNullException(nameof(navigationService));
            _dataService = dataService ?? throw new ArgumentNullException(nameof(dataService));

            _allRestaurants = _dataService.GetRestaurants();
            FilteredRestaurants = new ObservableCollection<Restaurant>(_allRestaurants);

            SelectCategoryCommand = new RelayCommand(ExecuteSelectCategory);
            ViewDetailsCommand = new RelayCommand(ExecuteViewDetails);
        }

        private void ExecuteSelectCategory(object categoryObj)
        {
            if (categoryObj is string category)
            {
                SelectedCategory = category;
            }
        }

        private void ExecuteViewDetails(object restaurantObj)
        {
            if (restaurantObj is Restaurant r)
            {
                SelectedRestaurant = r;
            }
        }

        /// <summary>
        /// Filters restaurants list reactively based on active category chips and search queries.
        /// </summary>
        private void ApplyFilters()
        {
            var results = _allRestaurants.AsEnumerable();

            // 1. Filter by category chip selection
            if (!string.Equals(SelectedCategory, "All", StringComparison.OrdinalIgnoreCase))
            {
                results = results.Where(r => string.Equals(r.Category, SelectedCategory, StringComparison.OrdinalIgnoreCase));
            }

            // 2. Filter by search string query
            if (!string.IsNullOrWhiteSpace(SearchQuery))
            {
                string searchLower = SearchQuery.ToLower();
                results = results.Where(r => r.Name.ToLower().Contains(searchLower) || r.Description.ToLower().Contains(searchLower));
            }

            // Update UI list safely
            FilteredRestaurants.Clear();
            foreach (var r in results)
            {
                FilteredRestaurants.Add(r);
            }
        }
    }
}
