using System;
using ZomatoClone.ViewModels;

namespace ZomatoClone.Services
{
    /// <summary>
    /// Practical implementation of the INavigationService.
    /// Utilizes a factory pattern so that view models are only instantiated when requested.
    /// </summary>
    public class NavigationService : INavigationService
    {
        private ViewModelBase _currentView;
        private readonly Func<Type, ViewModelBase> _viewModelFactory;

        public event Action CurrentViewChanged;

        public ViewModelBase CurrentView
        {
            get => _currentView;
            private set
            {
                if (_currentView != value)
                {
                    _currentView = value;
                    CurrentViewChanged?.Invoke();
                }
            }
        }

        /// <summary>
        /// Creates a NavigationService instance.
        /// </summary>
        /// <param name="viewModelFactory">A lambda function that resolves a ViewModel type to its instance.</param>
        public NavigationService(Func<Type, ViewModelBase> viewModelFactory)
        {
            _viewModelFactory = viewModelFactory ?? throw new ArgumentNullException(nameof(viewModelFactory));
        }

        /// <summary>
        /// Swaps the active view to a new ViewModel instance.
        /// </summary>
        public void NavigateTo<TViewModel>() where TViewModel : ViewModelBase
        {
            ViewModelBase viewModel = _viewModelFactory(typeof(TViewModel));
            CurrentView = viewModel;
        }

        /// <summary>
        /// Swaps the active view and supplies standard arguments (e.g. sending a Restaurant model to RestaurantDetailsView).
        /// </summary>
        public void NavigateTo<TViewModel>(object parameter) where TViewModel : ViewModelBase
        {
            ViewModelBase viewModel = _viewModelFactory(typeof(TViewModel));
            viewModel.SetNavigationParameter(parameter);
            CurrentView = viewModel;
        }
    }
}
