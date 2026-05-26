using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using ZomatoClone.Commands;
using ZomatoClone.Models;
using ZomatoClone.Services;

namespace ZomatoClone.ViewModels
{
    /// <summary>
    /// Manages the final checkout screen, binding customer address/phone details,
    /// delivery instructions, bill recap, and capturing transactional checkout.
    /// </summary>
    public class OrderSummaryViewModel : ViewModelBase
    {
        private readonly INavigationService _navigationService;
        private readonly IDataService _dataService;

        private string _customerName;
        public string CustomerName
        {
            get => _customerName;
            set => SetProperty(ref _customerName, value);
        }

        private string _deliveryAddress;
        public string DeliveryAddress
        {
            get => _deliveryAddress;
            set => SetProperty(ref _deliveryAddress, value);
        }

        private string _phoneNumber;
        public string PhoneNumber
        {
            get => _phoneNumber;
            set => SetProperty(ref _phoneNumber, value);
        }

        private string _deliveryInstructions;
        public string DeliveryInstructions
        {
            get => _deliveryInstructions;
            set => SetProperty(ref _deliveryInstructions, value);
        }

        // Checkout recap details
        public ObservableCollection<CartItem> OrderItems => _dataService.GetCartItems();
        public decimal Subtotal => _dataService.GetCartTotal();
        public decimal DeliveryFee => Subtotal > 30.00m || Subtotal == 0 ? 0.00m : 2.99m;
        public decimal Tax => Subtotal * 0.08m;
        public decimal GrandTotal => Subtotal + DeliveryFee + Tax;

        // UI state variables
        private bool _isOrderPlaced;
        public bool IsOrderPlaced
        {
            get => _isOrderPlaced;
            set => SetProperty(ref _isOrderPlaced, value);
        }

        private string _generatedOrderId;
        public string GeneratedOrderId
        {
            get => _generatedOrderId;
            set => SetProperty(ref _generatedOrderId, value);
        }

        public ICommand PlaceOrderCommand { get; }
        public ICommand GoBackToCartCommand { get; }
        public ICommand ReturnToHomeCommand { get; }

        public OrderSummaryViewModel(INavigationService navigationService, IDataService dataService)
        {
            _navigationService = navigationService ?? throw new ArgumentNullException(nameof(navigationService));
            _dataService = dataService ?? throw new ArgumentNullException(nameof(dataService));

            PlaceOrderCommand = new RelayCommand(ExecutePlaceOrder, CanPlaceOrder);
            GoBackToCartCommand = new RelayCommand(ExecuteGoBackToCart);
            ReturnToHomeCommand = new RelayCommand(ExecuteReturnToHome);

            LoadCustomerData();
        }

        private void LoadCustomerData()
        {
            var user = _dataService.GetCurrentUser();
            if (user != null)
            {
                CustomerName = user.FullName;
                DeliveryAddress = user.DeliveryAddress;
                PhoneNumber = user.PhoneNumber;
            }
        }

        private bool CanPlaceOrder()
        {
            // Require checkout details before allowing order completion
            return !string.IsNullOrWhiteSpace(CustomerName) &&
                   !string.IsNullOrWhiteSpace(DeliveryAddress) &&
                   !string.IsNullOrWhiteSpace(PhoneNumber) &&
                   OrderItems.Count > 0;
        }

        private void ExecutePlaceOrder()
        {
            var user = _dataService.GetCurrentUser() ?? new User();
            user.FullName = CustomerName.Trim();
            user.DeliveryAddress = DeliveryAddress.Trim();
            user.PhoneNumber = PhoneNumber.Trim();
            _dataService.SetCurrentUser(user);

            var order = new Order
            {
                CustomerName = CustomerName.Trim(),
                DeliveryAddress = DeliveryAddress.Trim(),
                PhoneNumber = PhoneNumber.Trim(),
                DeliveryInstructions = DeliveryInstructions?.Trim()
            };

            // Call mock service to compute and record the order receipt
            _dataService.PlaceOrder(order);
            GeneratedOrderId = order.OrderId;

            // Trigger the success modal/overlay
            IsOrderPlaced = true;

            // Clear the active shopping cart
            _dataService.ClearCart();
        }

        private void ExecuteGoBackToCart()
        {
            _navigationService.NavigateTo<CartViewModel>();
        }

        private void ExecuteReturnToHome()
        {
            IsOrderPlaced = false;
            _navigationService.NavigateTo<HomeViewModel>();
        }
    }
}
