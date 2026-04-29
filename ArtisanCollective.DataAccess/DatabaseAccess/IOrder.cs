namespace ArtisanCollective.DataAccess.DatabaseAccess;

public interface IOrder
{
    IEnumerable<Order>? getAllOrders();
    Order? GetOrderById(int OrderId);
    int CreateOrder(Order orderToAdd);
    bool UpdateOrder(Order orderToUpdate);
    bool DeleteOrderById(int OrderId);
}