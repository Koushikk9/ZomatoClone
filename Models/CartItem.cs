using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ZomatoClone.Models
{
    /// <summary>
    /// Represents an item selected by the user for purchase.
    /// Implements INotifyPropertyChanged so that when Quantity is updated,
    /// the UI dynamically recalculates and redraws the subtotals and checkout calculations.
    /// </summary>
    public class CartItem : INotifyPropertyChanged
    {
        private int _quantity;
        private MenuItem _item;

        public MenuItem Item
        {
            get => _item;
            set
            {
                if (_item != value)
                {
                    _item = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(Subtotal));
                }
            }
        }

        public int Quantity
        {
            get => _quantity;
            set
            {
                if (_quantity != value)
                {
                    _quantity = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(Subtotal));
                }
            }
        }

        /// <summary>
        /// Calculated property representing Quantity multiplied by the Unit Price.
        /// </summary>
        public decimal Subtotal => Item != null ? Item.Price * Quantity : 0;

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
