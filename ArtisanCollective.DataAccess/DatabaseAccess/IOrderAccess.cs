using ArtisanCollective.DataAccess.Model;

namespace ArtisanCollective.DataAccess.DatabaseAccess;

public interface IOrderAccess
{
    IEnumerable<Order>? getAllOrders();
    int CreateOrder(Order orderAccessToAdd);
    bool DeleteOrderById(int OrderId);
}