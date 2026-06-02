using ArtisanCollective.WebClient.Models;

namespace ArtisanCollective.WebClient.ServiceAccess
{
    public interface IOrderAccess
    {
        Task<bool> CreateOrderAsync(Order order);
        Task<IEnumerable<Order>?> GetOrdersByCustomerIdAsync(int customerId);  // ← ny til dropdown for profiler
        Task<IEnumerable<Order>?> GetOrdersBySellerIdAsync(int sellerId);      // ← ny til dropdown for profiler
    }
}
