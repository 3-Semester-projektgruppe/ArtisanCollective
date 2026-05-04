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


        //public async Task<bool> SaveOrderAsync(Order cart, int customerId = 1)
        //{
        //    bool wasOk = false;
        //    Order? orderToSave = new Order();
        //    orderToSave.ProductNO = cart.ProductNO;
        //    orderToSave.CustomerNO = customerId;
        //    if (orderToSave != null)
        //    {
        //        wasOk = await _orderAccess.CreateOrderAsync(orderToSave);
        //    }

        //    return wasOk;
        //}
        public async Task<bool> SaveOrderAsync(Order cart, int customerId = 1)
        {
            // Send én ordre per linje i kurven
            foreach (var line in cart.Lines)
            {
                Order orderToSave = new Order
                {
                    ProductNO = line.Jewelry.JewelryId,
                    CustomerNO = customerId,
                    Price = line.PricePerItem * line.Quantity
                };
                bool wasOk = await _orderAccess.CreateOrderAsync(orderToSave);
                if (!wasOk) return false;
            }
            return true;
        }
    }
}
