using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ZomatoClone.ViewModels
{
    /// <summary>
    /// Base class for all ViewModels in our MVVM application.
    /// Implements INotifyPropertyChanged to notify the XAML View when the C# backend data changes,
    /// so the UI automatically updates itself without needing messy code-behind logic.
    /// </summary>
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Fires the PropertyChanged event.
        /// [CallerMemberName] automatically extracts the calling property name,
        /// which prevents spelling errors when notifying the UI (e.g. OnPropertyChanged() inside a property getter/setter).
        /// </summary>
        /// <param name="propertyName">The name of the property that changed.</param>
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Helper to set values and automatically fire the OnPropertyChanged event if the value has changed.
        /// </summary>
        protected bool SetProperty<T>(ref T storage, T value, [CallerMemberName] string propertyName = null)
        {
            if (Equals(storage, value))
            {
                return false;
            }

            storage = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        /// <summary>
        /// Invoked when navigation service swaps to this ViewModel and supplies optional startup arguments.
        /// Derived classes override this to receive parameters.
        /// </summary>
        /// <param name="parameter">The data parameter passed from the caller.</param>
        public virtual void SetNavigationParameter(object parameter)
        {
        }
    }
}
