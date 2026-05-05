using ArtisanCollective.DataAccess.Model;

namespace ArtisanCollective.RestAPI.BusinessLogic
{
    public interface IOrderLogic
    {
        bool InsertOrderIntoDB(Order orderToSave);
        IEnumerable<Order> GetAllOrders();
        Order? GetOrderByID(int orderID);
    }
}
