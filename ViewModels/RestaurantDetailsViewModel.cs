using System;
using System.Collections.Generic;
using System.Windows.Input;
using ZomatoClone.Commands;
using ZomatoClone.Models;
using ZomatoClone.Services;

namespace ZomatoClone.ViewModels
{
    /// <summary>
    /// Governs the menu selections, quantity adjustments, and adding to shopping carts 
    /// for a specifically navigated restaurant profile.
    /// </summary>
    public class RestaurantDetailsViewModel : ViewModelBase
    {
        private readonly INavigationService _navigationService;
        private readonly IDataService _dataService;

        private Restaurant _currentRestaurant;
        public Restaurant CurrentRestaurant
        {
            get => _currentRestaurant;
            set => SetProperty(ref _currentRestaurant, value);
        }

        // Stores a backing dictionary for local item counts before cart additions (e.g. quantity selectors next to each food)
        private Dictionary<int, int> _itemQuantities = new Dictionary<int, int>();

        private string _notificationMessage;
        public string NotificationMessage
        {
            get => _notificationMessage;
            set => SetProperty(ref _notificationMessage, value);
        }

        public ICommand AddToCartCommand { get; }
        public ICommand GoBackCommand { get; }
        public ICommand GoToCartCommand { get; }

        public RestaurantDetailsViewModel(INavigationService navigationService, IDataService dataService)
        {
            _navigationService = navigationService ?? throw new ArgumentNullException(nameof(navigationService));
            _dataService = dataService ?? throw new ArgumentNullException(nameof(dataService));

            AddToCartCommand = new RelayCommand(ExecuteAddToCart);
            GoBackCommand = new RelayCommand(ExecuteGoBack);
            GoToCartCommand = new RelayCommand(ExecuteGoToCart);
        }

        /// <summary>
        /// Triggered automatically when navigating into the page, passing the Restaurant entity.
        /// </summary>
        public override void SetNavigationParameter(object parameter)
        {
            if (parameter is Restaurant r)
            {
                CurrentRestaurant = r;
                _itemQuantities.Clear();

                // Set default count (1) for each menu item in this restaurant
                foreach (var item in r.MenuItems)
                {
                    _itemQuantities[item.Id] = 1;
                }
            }
        }

        /// <summary>
        /// Reads or sets the quantity of a specific MenuItem before pressing Add to Cart.
        /// Useful for Binding inside XAML fields or custom item templates.
        /// </summary>
        public int GetQuantity(int itemId)
        {
            return _itemQuantities.ContainsKey(itemId) ? _itemQuantities[itemId] : 1;
        }

        public void ChangeQuantity(int itemId, int offset)
        {
            if (!_itemQuantities.ContainsKey(itemId))
            {
                _itemQuantities[itemId] = 1;
            }

            int nextVal = _itemQuantities[itemId] + offset;
            if (nextVal > 0)
            {
                _itemQuantities[itemId] = nextVal;
                // Force a general list re-bind or just notify properties if a template reads them
                OnPropertyChanged(nameof(CurrentRestaurant));
            }
        }

        private void ExecuteAddToCart(object itemObj)
        {
            if (itemObj is MenuItem menuItem)
            {
                int quantity = GetQuantity(menuItem.Id);
                _dataService.AddToCart(menuItem, quantity);

                // Highlight action with a brief screen notification
                NotificationMessage = $"Added {quantity}x {menuItem.Name} to cart successfully! 🛒";
                
                // Auto-clear message shortly after or upon next bindings
                System.Windows.Threading.DispatcherTimer timer = new System.Windows.Threading.DispatcherTimer
                {
                    Interval = TimeSpan.FromSeconds(3)
                };
                timer.Tick += (s, e) =>
                {
                    NotificationMessage = string.Empty;
                    timer.Stop();
                };
                timer.Start();
            }
        }

        private void ExecuteGoBack()
        {
            _navigationService.NavigateTo<HomeViewModel>();
        }

        private void ExecuteGoToCart()
        {
            _navigationService.NavigateTo<CartViewModel>();
        }
    }
}
