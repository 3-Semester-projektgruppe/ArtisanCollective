using ArtisanCollective.DataAccess.Model;
using ArtisanCollective.DataAccess.DatabaseAccess;

namespace ArtisanCollective.RestAPI.BusinessLogic
{
    public class OrderLogic : IOrderLogic
    {
        private readonly IOrderAccess _OrderAccess;
        private readonly IProductAccess _ProductAccess;
        public OrderLogic(IOrderAccess orderAccess) 
        {
            _OrderAccess = orderAccess;
        }

        public IEnumerable<Order> GetAllOrders()
        {
            return _OrderAccess.getAllOrders();
        }

        //public bool InsertOrderIntoDB(Order orderToSave)
        //{
        //    return _OrderAccess.CreateOrder(orderToSave) > 0;
        //}

        public bool InsertOrderIntoDB(Order orderToSave)
        {
            Product? product = _ProductAccess.GetProductById(orderToSave.ProductNO.Value);


        }
    }
}
