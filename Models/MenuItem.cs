namespace ZomatoClone.Models
{
    /// <summary>
    /// Represents a food item in a restaurant's menu.
    /// Holds name, price, subcategory (Starters/Mains), description, and dietary type.
    /// </summary>
    public class MenuItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; } // Starters, Main Course, Dessert, Drinks
        public string Description { get; set; }
        public bool IsVegetarian { get; set; }
    }
}
