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


        public async Task<bool> SaveOrderAsync(Order cart, int customerId)
        {
            cart.CustomerNO = customerId;
            cart.Customer = new Customer { CustomerID = customerId }; 
            return await _orderAccess.CreateOrderAsync(cart);
        }

        public async Task<IEnumerable<Order>?> GetOrdersByCustomerIdAsync(int customerId)  // ← ny
        {
            return await _orderAccess.GetOrdersByCustomerIdAsync(customerId);
        }

        public async Task<IEnumerable<Order>?> GetOrdersBySellerIdAsync(int sellerId)      // ← ny
        {
            return await _orderAccess.GetOrdersBySellerIdAsync(sellerId);
        }
    }
}
