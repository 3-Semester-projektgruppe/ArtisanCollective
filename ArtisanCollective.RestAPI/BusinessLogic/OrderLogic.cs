using ArtisanCollective.DataAccess.Model;
using ArtisanCollective.DataAccess.DatabaseAccess;

namespace ArtisanCollective.RestAPI.BusinessLogic
{
    public class OrderLogic : IOrderLogic
    {
        private readonly IOrderAccess _OrderAccess;
        public OrderLogic(IOrderLogic orderAccess) 
        {
            _OrderAccess = orderAccess;
        }
        public bool InsertOrderIntoDB(Order orderToSave)
        {
            return _OrderAccess.InsertOrderIntoDB(orderToSave);
        }
    }
}
