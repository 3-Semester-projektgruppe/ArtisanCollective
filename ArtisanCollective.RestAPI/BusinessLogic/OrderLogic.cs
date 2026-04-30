using ArtisanCollective.DataAccess.Model;
using ArtisanCollective.DataAccess.DatabaseAccess;

namespace ArtisanCollective.RestAPI.BusinessLogic
{
    public class OrderLogic : IOrderLogic
    {
        private readonly IOrderAccess _OrderAccess;
        public OrderLogic(IOrderAccess orderAccess) 
        {
            _OrderAccess = orderAccess;
        }

        public IEnumerable<Order> GetAllOrders()
        {
            return _OrderAccess.getAllOrders();
        }

        public bool InsertOrderIntoDB(Order orderToSave)
        {
            return _OrderAccess.CreateOrder(orderToSave) > 0;
        }
    }
}
