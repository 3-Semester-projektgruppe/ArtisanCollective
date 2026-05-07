using ArtisanCollective.WebClient.Models;
using ArtisanCollective.WebClient.ServiceAccess;

namespace ArtisanCollective.WebClient.BusinessLogic
{
    public class OrderLogic : IOrderLogic
    {
        private readonly IOrderAccess _orderAccess;
        public OrderLogic(IConfiguration inConfiguration)
        {
            _orderAccess = new OrderAccess(inConfiguration);
        }


        public async Task<bool> SaveOrderAsync(Order cart, int customerId = 1)
        {
            cart.CustomerNO = customerId;
            cart.Customer = new Customer { CustomerID = customerId }; 
            return await _orderAccess.CreateOrderAsync(cart);
        }
    }
}
