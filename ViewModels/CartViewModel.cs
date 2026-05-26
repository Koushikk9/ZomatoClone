using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using ZomatoClone.Commands;
using ZomatoClone.Models;
using ZomatoClone.Services;

namespace ZomatoClone.ViewModels
{
    /// <summary>
    /// Coordinates the shopping cart items list, quantity updates, subtotal changes, 
    /// taxes and delivery adjustments, and transition to checkout.
    /// </summary>
    public class CartViewModel : ViewModelBase
    {
        private readonly INavigationService _navigationService;
        private readonly IDataService _dataService;

        public ObservableCollection<CartItem> CartItems => _dataService.GetCartItems();

        public decimal Subtotal => _dataService.GetCartTotal();
        public decimal DeliveryFee => Subtotal > 30.00m || Subtotal == 0 ? 0.00m : 2.99m;
        public decimal Tax => Subtotal * 0.08m; // 8% food sales tax
        public decimal GrandTotal => Subtotal + DeliveryFee + Tax;

        public bool IsCartEmpty => CartItems.Count == 0;

        public ICommand IncreaseQuantityCommand { get; }
        public ICommand DecreaseQuantityCommand { get; }
        public ICommand RemoveItemCommand { get; }
        public ICommand CheckoutCommand { get; }
        public ICommand ContinueShoppingCommand { get; }

        public CartViewModel(INavigationService navigationService, IDataService dataService)
        {
            _navigationService = navigationService ?? throw new ArgumentNullException(nameof(navigationService));
            _dataService = dataService ?? throw new ArgumentNullException(nameof(dataService));

            IncreaseQuantityCommand = new RelayCommand(ExecuteIncreaseQuantity);
            DecreaseQuantityCommand = new RelayCommand(ExecuteDecreaseQuantity);
            RemoveItemCommand = new RelayCommand(ExecuteRemoveItem);
            CheckoutCommand = new RelayCommand(ExecuteCheckout, CanCheckout);
            ContinueShoppingCommand = new RelayCommand(ExecuteContinueShopping);

            // Hook collection changes so we can notify the UI to recalculate when items are added or removed
            CartItems.CollectionChanged += (s, e) => OnCartChanged();

            // Hook inside each individual item in case its internal quantity field changes
            foreach (var item in CartItems)
            {
                item.PropertyChanged += OnItemPropertyChanged;
            }
        }

        private void OnCartChanged()
        {
            // Re-subscribe or unsubscribe item properties
            foreach (var item in CartItems)
            {
                item.PropertyChanged -= OnItemPropertyChanged;
                item.PropertyChanged += OnItemPropertyChanged;
            }

            RecalculateTotals();
        }

        private void OnItemPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(CartItem.Quantity) || e.PropertyName == nameof(CartItem.Subtotal))
            {
                RecalculateTotals();
            }
        }

        private void RecalculateTotals()
        {
            OnPropertyChanged(nameof(Subtotal));
            OnPropertyChanged(nameof(DeliveryFee));
            OnPropertyChanged(nameof(Tax));
            OnPropertyChanged(nameof(GrandTotal));
            OnPropertyChanged(nameof(IsCartEmpty));
        }

        private void ExecuteIncreaseQuantity(object cartItemObj)
        {
            if (cartItemObj is CartItem item)
            {
                item.Quantity++;
            }
        }

        private void ExecuteDecreaseQuantity(object cartItemObj)
        {
            if (cartItemObj is CartItem item)
            {
                if (item.Quantity > 1)
                {
                    item.Quantity--;
                }
                else
                {
                    _dataService.RemoveFromCart(item);
                }
            }
        }

        private void ExecuteRemoveItem(object cartItemObj)
        {
            if (cartItemObj is CartItem item)
            {
                _dataService.RemoveFromCart(item);
            }
        }

        private bool CanCheckout()
        {
            return !IsCartEmpty;
        }

        private void ExecuteCheckout()
        {
            _navigationService.NavigateTo<OrderSummaryViewModel>();
        }

        private void ExecuteContinueShopping()
        {
            _navigationService.NavigateTo<HomeViewModel>();
        }
    }
}
