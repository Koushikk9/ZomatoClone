using System.Collections.Generic;

namespace ZomatoClone.Models
{
    /// <summary>
    /// Represents a restaurant displayed on the home dashboard.
    /// Includes rating, category, delivery time, and the list of menu items.
    /// </summary>
    public class Restaurant
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Rating { get; set; }
        public string Category { get; set; }
        public string DeliveryTime { get; set; }
        public string Description { get; set; }
        public string VectorColor { get; set; } // Hex code for modern dynamic card gradient
        public string VectorIcon { get; set; }  // Symbol/Letter to render dynamically in modern UI cards
        public List<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
    }
}
