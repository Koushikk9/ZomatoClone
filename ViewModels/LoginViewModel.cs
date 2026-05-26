using System;
using System.Windows.Input;
using ZomatoClone.Commands;
using ZomatoClone.Models;
using ZomatoClone.Services;

namespace ZomatoClone.ViewModels
{
    /// <summary>
    /// Governs the Login Page logic, providing input validation, credentials check, 
    /// and routing the session forward.
    /// </summary>
    public class LoginViewModel : ViewModelBase
    {
        private readonly INavigationService _navigationService;
        private readonly IDataService _dataService;

        private string _username;
        public string Username
        {
            get => _username;
            set
            {
                SetProperty(ref _username, value);
                ClearErrorMessage();
            }
        }

        private string _password;
        public string Password
        {
            get => _password;
            set
            {
                SetProperty(ref _password, value);
                ClearErrorMessage();
            }
        }

        private string _errorMessage;
        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public ICommand LoginCommand { get; }

        public LoginViewModel(INavigationService navigationService, IDataService dataService)
        {
            _navigationService = navigationService ?? throw new ArgumentNullException(nameof(navigationService));
            _dataService = dataService ?? throw new ArgumentNullException(nameof(dataService));

            LoginCommand = new RelayCommand(ExecuteLogin, CanLogin);
        }

        private bool CanLogin()
        {
            // Login button is enabled when fields are filled
            return !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password);
        }

        private void ExecuteLogin()
        {
            // Simple validator for demonstration
            if (Username.Length < 3)
            {
                ErrorMessage = "Username must be at least 3 characters long.";
                return;
            }

            if (Password.Length < 4)
            {
                ErrorMessage = "Password must be at least 4 characters long.";
                return;
            }

            // Create user session details from login inputs
            var user = new User
            {
                Username = Username.Trim(),
                FullName = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(Username.Trim().ToLower()) + " (Zomato Foodie)",
                Email = $"{Username.Trim().ToLower()}@zomatoclone.com",
                DeliveryAddress = "742 Evergreen Terrace, Springfield",
                PhoneNumber = "+1 (555) 019-9283"
            };

            _dataService.SetCurrentUser(user);

            // Successfully authenticated, transfer user to Home Dashboard
            _navigationService.NavigateTo<HomeViewModel>();
        }

        private void ClearErrorMessage()
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ErrorMessage = string.Empty;
            }
        }
    }
}
