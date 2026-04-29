namespace ArtisanCollective.DataAccess.DatabaseAccess;

public interface IOrder
{
    IEnumerable<OrderAccess>? getAllOrders();
    int CreateOrder(OrderAccess orderAccessToAdd);
    bool DeleteOrderById(int OrderId);
}