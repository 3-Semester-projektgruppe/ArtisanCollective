using ArtisanCollective.WebClient.Models;
using ArtisanCollective.WebClient.ServiceAccess;

namespace ArtisanCollective.WebClient.BusinessLogic
{
    public class OrderLogic
    {
        private readonly IOrderAccess _orderAccess;
        public OrderLogic(IConfiguration inConfiguration)
        {
            _orderAccess = new OrderAccess(inConfiguration);
        }


        public async Task<bool> SaveOrderAsync(int productId, int customerId = 1)
        {
            bool wasOk = false;
            Order? orderToSave = new Order();
            orderToSave.ProductNO = productId;
            orderToSave.CustomerNO = customerId;
            if (orderToSave != null)
            {
                wasOk = await _orderAccess.CreateOrderAsync(orderToSave);
            }

            return wasOk;
        }
    }
}
