using System.Windows;
using System.Windows.Controls;
using ZomatoClone.ViewModels;

namespace ZomatoClone.Views
{
    /// <summary>
    /// Interaction logic for LoginView.xaml
    /// </summary>
    public partial class LoginView : UserControl
    {
        public LoginView()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Captures password changes securely and assigns them to the ViewModel.
        /// Since PasswordBox.Password is not a dependency property for cybersecurity reasons,
        /// this event handler bridges the gap in a standard, clean MVVM fashion.
        /// </summary>
        private void TxtPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel viewModel && sender is PasswordBox pb)
            {
                viewModel.Password = pb.Password;
            }
        }
    }
}
