
using ArtisanCollective.DesktopClient.BusinessLogic;
using ArtisanCollective.DesktopClient.Model;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Net;
using System.Text;
using System.Timers;

namespace ArtisanCollective.DesktopClient.ServiceAccess
{
    public class OrderAccess : ServiceConnection, IOrderAccess
    {
        

        public OrderAccess(IConfiguration inConfiguration):
        
            base(inConfiguration["serviceUrlToUse"])
        { }

     public async Task<IEnumerable<Order?>?> GetOrderAsync(Order order)
        {
            IEnumerable<Order>? ordersFromService = null;
            UseUrl = BaseUrl;
            bool oneOrderById = (order.OrderId > 0);
            if (oneOrderById) 
            {
                UseUrl += order.OrderId;
            }
            try
            {
                var serviceResponse = await base.CallServiceGetAsync();
                //is success (200-299)
                if (serviceResponse != null && serviceResponse.IsSuccessStatusCode)
                {
                    // 200 with data returned
                    if (serviceResponse.StatusCode == HttpStatusCode.OK)
                {
                        string responseData = await serviceResponse.Content.ReadAsStringAsync();
                        // if asked for 1 gamer - else asked for all gamers
                        if (oneOrderById)
                        {
                            Order? foundOrder = JsonConvert.DeserializeObject<Order>(responseData);
                            if (foundOrder != null)
                            {
                                ordersFromService = new List<Order> { foundOrder };  // Must return list
                            }
                        }
                        else
                        {
                            ordersFromService = JsonConvert.DeserializeObject<List<Order>>(responseData);
                        }
                    }
                    else if (serviceResponse.StatusCode == HttpStatusCode.NoContent)
                    {    // 204
                        ordersFromService = new List<Order>();
                    }
                }
                else
                {
                    Debug.WriteLine("Error: HTTP statuscode not in 200-Range");
                }
            }
            catch (Exception exc)
            {
                Debug.WriteLine("Error: " + exc.ToString());
                ordersFromService = null;
            }
            return ordersFromService;
        }
            
    }
    
}
