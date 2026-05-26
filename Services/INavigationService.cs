using System;
using ZomatoClone.ViewModels;

namespace ZomatoClone.Services
{
    /// <summary>
    /// Contract defining the page navigation system of our WPF application.
    /// It keeps the ViewModels decoupled from specific page transitions.
    /// </summary>
    public interface INavigationService
    {
        /// <summary>
        /// Represents the currently active view model shown in the main ContentControl.
        /// </summary>
        ViewModelBase CurrentView { get; }

        /// <summary>
        /// Fired when the active view transitions, notifying the shell to update.
        /// </summary>
        event Action CurrentViewChanged;

        /// <summary>
        /// Navigates to a specific ViewModel type.
        /// </summary>
        void NavigateTo<TViewModel>() where TViewModel : ViewModelBase;

        /// <summary>
        /// Navigates to a specific ViewModel type and passes data parameters.
        /// </summary>
        void NavigateTo<TViewModel>(object parameter) where TViewModel : ViewModelBase;
    }
}
