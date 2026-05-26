using System.Collections.Generic;
using System.Collections.ObjectModel;
using ZomatoClone.Models;

namespace ZomatoClone.Services
{
    /// <summary>
    /// Service contract managing mock data queries, shopping cart sessions, 
    /// active user models, and checkout order completions.
    /// </summary>
    public interface IDataService
    {
        /// <summary>
        /// Retrieves the complete list of mock gourmet restaurants.
        /// </summary>
        List<Restaurant> GetRestaurants();

        /// <summary>
        /// Retrieves the active customer shopping cart items.
        /// </summary>
        ObservableCollection<CartItem> GetCartItems();

        /// <summary>
        /// Adds a meal item to the cart or increments its quantity if it already exists.
        /// </summary>
        void AddToCart(MenuItem item, int quantity);

        /// <summary>
        /// Removes a specific meal item completely from the cart.
        /// </summary>
        void RemoveFromCart(CartItem cartItem);

        /// <summary>
        /// Empties the shopping cart on successful order placement.
        /// </summary>
        void ClearCart();

        /// <summary>
        /// Computes the overall price summation of items in the cart.
        /// </summary>
        decimal GetCartTotal();

        /// <summary>
        /// Gets the currently authenticated user profile.
        /// </summary>
        User GetCurrentUser();

        /// <summary>
        /// Sets the logged-in user profile.
        /// </summary>
        void SetCurrentUser(User user);

        /// <summary>
        /// Places a finalized order and records details.
        /// </summary>
        void PlaceOrder(Order order);
    }
}
