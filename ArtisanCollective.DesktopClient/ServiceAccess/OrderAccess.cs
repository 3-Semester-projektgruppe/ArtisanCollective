using ArtisanCollective.DesktopClient.Model;
using ArtisanCollective.WebClient.ServiceAccess;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Net;


namespace ArtisanCollective.DesktopClient.ServiceAccess
{
    public class OrderAccess : ServiceConnection, IOrderAccess
    {
        public OrderAccess(): base("http://localhost:5273/order") { }


        //public OrderAccess(IConfiguration inConfiguration): base ("")


        //{ BaseUrl = "http://localhost:5273/"; }

        
     public async Task<IEnumerable<Order>?>? GetOrdersAsync(int id =-1)
        {
            
            IEnumerable<Order>? ordersFromService = null;

            //UseUrl = "http://localhost:5273/" + "order";
            UseUrl = BaseUrl; // + "order";
            bool oneOrderById = (id > 0);
            if (oneOrderById) 
            {
                UseUrl += id;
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
                        // if asked for 1 order - else asked for all orders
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
                    {    
                        // 204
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
