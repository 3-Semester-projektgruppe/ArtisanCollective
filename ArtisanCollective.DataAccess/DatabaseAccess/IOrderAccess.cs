using ArtisanCollective.DataAccess.Model;

namespace ArtisanCollective.DataAccess.DatabaseAccess;

public interface IOrderAccess
{
    IEnumerable<Order>? getAllOrders();
    Order? GetOrderByID(int orderID);
    int CreateOrder(Order orderAccessToAdd);
    bool DeleteOrderById(int OrderId);
}