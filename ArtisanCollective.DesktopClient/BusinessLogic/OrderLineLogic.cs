using ArtisanCollective.DesktopClient.Model;
using ArtisanCollective.DesktopClient.ServiceAccess;
using Microsoft.Extensions.Configuration;
using System;


namespace ArtisanCollective.DesktopClient.BusinessLogic
{
    public class OrderLineLogic
    {
        private readonly IOrderLineAccess _orderLineAccess;

        public OrderLineLogic()
        {
        }

        public OrderLineLogic(IConfiguration inConfiguration)
        {
            _orderLineAccess = new OrderLineAccess(inConfiguration);
        }

        public async Task<IEnumerable<OrderLine>?> GetAllOrderLinesAsync() 
        {
            IEnumerable<OrderLine>? foundOrderLines = null;
            if (_orderLineAccess != null)
            {
                foundOrderLines = await _orderLineAccess.GetOrderLinesAsync();
            }
            return foundOrderLines;
        }
    }
}
