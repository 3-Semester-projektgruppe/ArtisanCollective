using ArtisanCollective.WebClient.Models;

namespace ArtisanCollective.WebClient.BusinessLogic;

public interface IOrderLogic
{
    Task<bool> SaveOrderAsync(Order cart, int customerId = 1);
    Task<IEnumerable<Order>?> GetOrdersByCustomerIdAsync(int customerId);  // ← ny mbc
    Task<IEnumerable<Order>?> GetOrdersBySellerIdAsync(int sellerId);      // ny mbc
}