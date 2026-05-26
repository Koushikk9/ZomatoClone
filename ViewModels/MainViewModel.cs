using System;
using System.Windows.Input;
using ZomatoClone.Commands;
using ZomatoClone.Services;

namespace ZomatoClone.ViewModels
{
    /// <summary>
    /// The parent shell ViewModel governing the entire desktop window.
    /// It binds to MainWindow and coordinates transitions, top menus, and global app actions.
    /// </summary>
    public class MainViewModel : ViewModelBase
    {
        private readonly INavigationService _navigationService;
        private readonly IDataService _dataService;

        public INavigationService Navigation => _navigationService;
        public IDataService Data => _dataService;

        /// <summary>
        /// Bound directly to the main ContentControl in MainWindow.xaml.
        /// Whenever this changes, WPF updates the displayed view!
        /// </summary>
        public ViewModelBase CurrentViewModel => _navigationService.CurrentView;

        // Global Action Commands (Header Nav Buttons)
        public ICommand NavigateHomeCommand { get; }
        public ICommand NavigateCartCommand { get; }
        public ICommand LogoutCommand { get; }

        private bool _isHeaderVisible;
        public bool IsHeaderVisible
        {
            get => _isHeaderVisible;
            set => SetProperty(ref _isHeaderVisible, value);
        }

        private string _usernameDisplay;
        public string UsernameDisplay
        {
            get => _usernameDisplay;
            set => SetProperty(ref _usernameDisplay, value);
        }

        private int _cartItemCount;
        public int CartItemCount
        {
            get => _cartItemCount;
            set => SetProperty(ref _cartItemCount, value);
        }

        public MainViewModel(INavigationService navigationService, IDataService dataService)
        {
            _navigationService = navigationService ?? throw new ArgumentNullException(nameof(navigationService));
            _dataService = dataService ?? throw new ArgumentNullException(nameof(dataService));

            // Watch for changes in the active page so we can notify our shell bindings
            _navigationService.CurrentViewChanged += OnCurrentViewChanged;

            // Wire up header clicks
            NavigateHomeCommand = new RelayCommand(ExecuteNavigateHome, CanNavigateToHeaderItems);
            NavigateCartCommand = new RelayCommand(ExecuteNavigateCart, CanNavigateToHeaderItems);
            LogoutCommand = new RelayCommand(ExecuteLogout);

            // Dynamically count cart sizes to update badge counts on the top toolbar
            _dataService.GetCartItems().CollectionChanged += (s, e) => UpdateCartItemCount();

            // Start the application at the Login view
            IsHeaderVisible = false;
            _navigationService.NavigateTo<LoginViewModel>();
        }

        private void OnCurrentViewChanged()
        {
            OnPropertyChanged(nameof(CurrentViewModel));

            // Show or hide the global header depending on the active page
            // (We hide it on the Login view and show it on Home, Details, Cart, etc.)
            IsHeaderVisible = !(CurrentViewModel is LoginViewModel);

            if (IsHeaderVisible)
            {
                var currentUser = _dataService.GetCurrentUser();
                UsernameDisplay = currentUser != null ? currentUser.FullName : "Foodie Guest";
                UpdateCartItemCount();
            }
        }

        private void UpdateCartItemCount()
        {
            CartItemCount = _dataService.GetCartItems().Count;
        }

        private bool CanNavigateToHeaderItems()
        {
            // Only allow top header clicks if the user isn't stuck on the login screen
            return IsHeaderVisible;
        }

        private void ExecuteNavigateHome()
        {
            _navigationService.NavigateTo<HomeViewModel>();
        }

        private void ExecuteNavigateCart()
        {
            _navigationService.NavigateTo<CartViewModel>();
        }

        private void ExecuteLogout()
        {
            _dataService.ClearCart();
            _dataService.SetCurrentUser(null);
            _navigationService.NavigateTo<LoginViewModel>();
        }
    }
}
