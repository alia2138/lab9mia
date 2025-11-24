using FoodDeliveryAPI.Models;

namespace FoodDeliveryAPI.Data
{
    public static class InMemoryData
    {
        public static List<User> Users { get; } = new();
        public static List<Order> Orders { get; } = new();
        public static List<Restaurant> Restaurants { get; } = new();
    }
}
