using ArtisanCollective.DataAccess.Model;
using ArtisanCollective.DataAccess.Model;

namespace ArtisanCollective.RestAPI.BusinessLogic
{
    public interface IOrderLogic
    {
        bool InsertOrderIntoDB(Order orderToSave);
        IEnumerable<Order> GetAllOrders();
        Order? GetOrderByID(int orderID);

        IEnumerable<Order>? GetOrdersByCustomerId(int customerId);  // ← ny
        IEnumerable<Order>? GetOrdersBySellerId(int sellerId);      // ← ny
    }
}
