using ArtisanCollective.DataAccess.Model;
//using ArtisanCollective.DataAccess.Model;

namespace ArtisanCollective.RestAPI.BusinessLogic
{
    public interface IOrderLogic
    {
        bool InsertOrderIntoDB(Order orderToSave);
        IEnumerable<Order> GetAllOrders();
        Order? GetOrderByID(int orderID);

          Task<IEnumerable<Order>?> GetOrdersByCustomerIdAsync(int customerId);
          Task<IEnumerable<Order>?> GetOrdersBySellerIdAsync(int sellerId);

       // Task<IEnumerable<Order>?> GetOrdersByCustomerIdAsync(int customerId);
        //Task<IEnumerable<Order>?> GetOrdersBySellerIdAsync(int sellerId);
        object? GetOrdersBySellerId(int sellerId);
        object? GetOrdersByCustomerId(int customerId);
    }
}
