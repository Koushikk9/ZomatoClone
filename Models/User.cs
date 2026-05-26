namespace ZomatoClone.Models
{
    /// <summary>
    /// Represents the user/customer model in the system.
    /// In a real-world application, this would hold user profiles and session tokens.
    /// </summary>
    public class User
    {
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string DeliveryAddress { get; set; }
        public string PhoneNumber { get; set; }
    }
}
