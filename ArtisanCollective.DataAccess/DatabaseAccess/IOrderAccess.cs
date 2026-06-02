using ArtisanCollective.DataAccess.Model;

namespace ArtisanCollective.DataAccess.DatabaseAccess;

public interface IOrderAccess
{
    IEnumerable<Order>? getAllOrders();
    Order? GetOrderByID(int orderID);
    int CreateOrder(Order orderAccessToAdd);
    bool DeleteOrderById(int OrderId);
    IEnumerable<Order>? GetOrdersByCustomerId(int customerId);  // ← ny
    IEnumerable<Order>? GetOrdersBySellerId(int sellerId);      // ← ny
    Task<IEnumerable<Order>?> GetOrdersByCustomerIdAsync(int customerId);
    Task<IEnumerable<Order>?> GetOrdersBySellerIdAsync(int sellerId);
}