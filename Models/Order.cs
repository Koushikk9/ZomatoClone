using System;
using System.Collections.Generic;

namespace ZomatoClone.Models
{
    /// <summary>
    /// Holds delivery and checkout information for an ordered meal.
    /// Used by the OrderSummaryViewModel to represent a finalized transaction.
    /// </summary>
    public class Order
    {
        public string OrderId { get; set; }
        public string CustomerName { get; set; }
        public string DeliveryAddress { get; set; }
        public string PhoneNumber { get; set; }
        public List<CartItem> Items { get; set; } = new List<CartItem>();
        public decimal TotalPrice { get; set; }
        public DateTime OrderTime { get; set; }
        public string DeliveryInstructions { get; set; }
    }
}
