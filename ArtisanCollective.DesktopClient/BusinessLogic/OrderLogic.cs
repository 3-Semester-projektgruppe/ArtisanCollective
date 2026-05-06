using ArtisanCollective.DesktopClient.Model;
using ArtisanCollective.DesktopClient.ServiceAccess;
using ArtisanCollective.WebClient.ServiceAccess;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;

namespace ArtisanCollective.DesktopClient.BusinessLogic
{
    public class OrderLogic
    {
        private readonly IOrderAccess _orderAccess;
        public OrderLogic(IConfiguration inConfiguration)
        {
            _orderAccess = new OrderAccess(inConfiguration);
        }

        public async Task<IEnumerable<Order>?> GetAllOrdersAsync()
        {
            IEnumerable<Order>? foundOrders = null;
            if (_orderAccess != null)
            {
                foundOrders = await _orderAccess.GetOrdersAsync();
            }
            return foundOrders;
        }
    }
}
