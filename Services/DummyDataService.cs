using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using ZomatoClone.Models;

namespace ZomatoClone.Services
{
    /// <summary>
    /// Implements the IDataService interface, loading realistic gourmet Zomato data structures 
    /// in-memory to provide mock listings, item search, shopping cart sessions, and checkout capabilities.
    /// </summary>
    public class DummyDataService : IDataService
    {
        private readonly List<Restaurant> _restaurants;
        private readonly ObservableCollection<CartItem> _cartItems;
        private User _currentUser;

        public DummyDataService()
        {
            _cartItems = new ObservableCollection<CartItem>();
            _restaurants = GenerateDummyRestaurants();
            
            // Set up a default guest user for checkout convenience (can be overwritten by Login)
            _currentUser = new User
            {
                Username = "guest",
                FullName = "Zomato Lover",
                Email = "guest@zomatoclone.com",
                DeliveryAddress = "456 Appetite Avenue, Foodie District, NY",
                PhoneNumber = "+1 (555) 732-8432"
            };
        }

        public List<Restaurant> GetRestaurants()
        {
            return _restaurants;
        }

        public ObservableCollection<CartItem> GetCartItems()
        {
            return _cartItems;
        }

        public void AddToCart(MenuItem item, int quantity)
        {
            if (item == null || quantity <= 0) return;

            var existingItem = _cartItems.FirstOrDefault(c => c.Item.Id == item.Id);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                _cartItems.Add(new CartItem { Item = item, Quantity = quantity });
            }
        }

        public void RemoveFromCart(CartItem cartItem)
        {
            if (cartItem != null && _cartItems.Contains(cartItem))
            {
                _cartItems.Remove(cartItem);
            }
        }

        public void ClearCart()
        {
            _cartItems.Clear();
        }

        public decimal GetCartTotal()
        {
            return _cartItems.Sum(c => c.Subtotal);
        }

        public User GetCurrentUser()
        {
            return _currentUser;
        }

        public void SetCurrentUser(User user)
        {
            _currentUser = user;
        }

        public void PlaceOrder(Order order)
        {
            // In a real application, this would post a JSON payload to a REST API or insert into a database.
            // For learning purposes, we simulate successful order capture:
            order.OrderId = "ZMT-" + new Random().Next(100000, 999999);
            order.OrderTime = DateTime.Now;
            order.TotalPrice = GetCartTotal();
            order.Items = _cartItems.ToList();
        }

        private List<Restaurant> GenerateDummyRestaurants()
        {
            return new List<Restaurant>
            {
                new Restaurant
                {
                    Id = 1,
                    Name = "The Pizza Palace",
                    Rating = 4.8,
                    Category = "Pizza",
                    DeliveryTime = "25 mins",
                    Description = "Authentic wood-fired Neapolitan pizzas and freshly rolled pasta.",
                    VectorColor = "#FF6B6B", // Vibrant Red/Coral
                    VectorIcon = "🍕",
                    MenuItems = new List<MenuItem>
                    {
                        new MenuItem { Id = 101, Name = "Margherita Basilico", Price = 12.99m, Category = "Pizzas", Description = "Fresh mozzarella, organic sweet tomato sauce, fresh fragrant basil leaves, extra virgin olive oil.", IsVegetarian = true },
                        new MenuItem { Id = 102, Name = "Diablo Spicy Pepperoni", Price = 14.99m, Category = "Pizzas", Description = "Double loaded spicy pepperoni, mozzarella cheese, jalapeños, and hot honey drizzle.", IsVegetarian = false },
                        new MenuItem { Id = 103, Name = "Creamy Garlic Breadsticks", Price = 5.99m, Category = "Starters", Description = "Freshly baked garlic breadsticks brushed with melted butter and served with cheesy marinara dip.", IsVegetarian = true },
                        new MenuItem { Id = 104, Name = "Tiramisu Classico", Price = 6.99m, Category = "Desserts", Description = "Traditional Italian espresso-soaked ladyfingers layered with rich whipped mascarpone cream.", IsVegetarian = true }
                    }
                },
                new Restaurant
                {
                    Id = 2,
                    Name = "Burger Bistro & Co.",
                    Rating = 4.5,
                    Category = "Burgers",
                    DeliveryTime = "20 mins",
                    Description = "Artisanal dry-aged beef burgers layered with gourmet melted cheeses and house sauces.",
                    VectorColor = "#FFA801", // Golden Orange
                    VectorIcon = "🍔",
                    MenuItems = new List<MenuItem>
                    {
                        new MenuItem { Id = 201, Name = "The Ultimate Beast Burger", Price = 13.99m, Category = "Burgers", Description = "Double dry-aged beef patties, crispy cheddar cheese skirt, caramelized onions, smoked bacon, and Bistro secret sauce.", IsVegetarian = false },
                        new MenuItem { Id = 202, Name = "Crispy Garden Patty Burger", Price = 11.99m, Category = "Burgers", Description = "Handcrafted organic black bean & quinoa patty, smashed avocado, field greens, and sweet chili aioli.", IsVegetarian = true },
                        new MenuItem { Id = 203, Name = "Truffle Parm Fries", Price = 4.99m, Category = "Starters", Description = "Thick-cut golden skin-on fries tossed in white truffle oil, grated parmesan, and rosemary salt.", IsVegetarian = true },
                        new MenuItem { Id = 204, Name = "Fudge Craft Milkshake", Price = 5.49m, Category = "Beverages", Description = "Rich vanilla bean ice cream blended with Belgian chocolate fudge and topped with whipped marshmallow.", IsVegetarian = true }
                    }
                },
                new Restaurant
                {
                    Id = 3,
                    Name = "Spicy Tandoor House",
                    Rating = 4.6,
                    Category = "Indian",
                    DeliveryTime = "35 mins",
                    Description = "Rich heritage North-Indian curries, spicy tandoori skewers, and piping hot garlic naans.",
                    VectorColor = "#FF4E00", // Fiery Orange
                    VectorIcon = "🍛",
                    MenuItems = new List<MenuItem>
                    {
                        new MenuItem { Id = 301, Name = "Butter Chicken Delhi Style", Price = 15.49m, Category = "Curries", Description = "Tender tandoori chicken chunks simmered in a velvety tomato and cashew butter sauce laced with fenugreek.", IsVegetarian = false },
                        new MenuItem { Id = 302, Name = "Paneer Tikka Masala", Price = 14.49m, Category = "Curries", Description = "Roasted marinated cottage cheese cubes cooked in a thick spiced onion-tomato gravy.", IsVegetarian = true },
                        new MenuItem { Id = 303, Name = "Flaky Garlic Butter Naan", Price = 2.99m, Category = "Breads", Description = "Fresh leavened flatbread cooked in a charcoal clay oven and brushed with garlic ghee.", IsVegetarian = true },
                        new MenuItem { Id = 304, Name = "Mango Lassi Cooler", Price = 3.99m, Category = "Beverages", Description = "Refreshing thick yogurt blend flavored with Alphonso mango pulp and cardamom.", IsVegetarian = true }
                    }
                },
                new Restaurant
                {
                    Id = 4,
                    Name = "Sweet Delights Patisserie",
                    Rating = 4.9,
                    Category = "Desserts",
                    DeliveryTime = "15 mins",
                    Description = "Luxurious french macarons, layered pastry slices, and freshly roasted single-origin coffees.",
                    VectorColor = "#EF5777", // Soft Pastel Pink
                    VectorIcon = "🍰",
                    MenuItems = new List<MenuItem>
                    {
                        new MenuItem { Id = 401, Name = "Belgian Chocolate Lava Cake", Price = 7.49m, Category = "Cakes", Description = "Indulgent warm chocolate cake with a molten dark chocolate center, served with vanilla bean gelato.", IsVegetarian = true },
                        new MenuItem { Id = 402, Name = "Salted Caramel Macarons (Pack of 5)", Price = 8.99m, Category = "Pastries", Description = "Almond meringue shells filled with rich sea salt caramel ganache.", IsVegetarian = true },
                        new MenuItem { Id = 403, Name = "Cold Brew Latte Crush", Price = 4.49m, Category = "Beverages", Description = "24-hour slow steeped cold brew coffee served over ice with sweetened almond cream.", IsVegetarian = true }
                    }
                },
                new Restaurant
                {
                    Id = 5,
                    Name = "Noodle Wok Express",
                    Rating = 4.3,
                    Category = "Asian",
                    DeliveryTime = "30 mins",
                    Description = "Sizzling stir-fried noodle boxes, steamed dim sum dumplings, and traditional broths.",
                    VectorColor = "#05C46B", // Emerald Green
                    VectorIcon = "🥢",
                    MenuItems = new List<MenuItem>
                    {
                        new MenuItem { Id = 501, Name = "Szechuan Chili Noodle Wok", Price = 12.49m, Category = "Noodles", Description = "Hand-pulled wheat noodles tossed in high flame wok with garlic, ginger, and a spicy chili paste.", IsVegetarian = true },
                        new MenuItem { Id = 502, Name = "Glazed Teriyaki Chicken Bowl", Price = 13.49m, Category = "Rice Bowls", Description = "Flame-grilled chicken strips glazed in sticky house sweet teriyaki sauce over steamed jasmine rice.", IsVegetarian = false },
                        new MenuItem { Id = 503, Name = "Pan-Seared Pork Dim Sum (6 pcs)", Price = 6.99m, Category = "Dumplings", Description = "Steamed then pan-crisped dumplings stuffed with seasoned minced pork and green onions.", IsVegetarian = false },
                        new MenuItem { Id = 504, Name = "Jasmine Green Honey Tea", Price = 3.49m, Category = "Beverages", Description = "Delicately brewed green tea sweetened with organic raw honey and fresh lemon squeeze.", IsVegetarian = true }
                    }
                }
            };
        }
    }
}
