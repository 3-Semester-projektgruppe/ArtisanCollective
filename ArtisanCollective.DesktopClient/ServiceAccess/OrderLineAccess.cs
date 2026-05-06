using ArtisanCollective.DesktopClient.Model;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Net;


namespace ArtisanCollective.DesktopClient.ServiceAccess
{
    public class OrderLineAccess : ServiceConnection, IOrderLineAccess
    {


        public OrderLineAccess(IConfiguration inConfiguration) :

            base(inConfiguration["serviceUrlToUse"])
        { }


        public async Task<IEnumerable<OrderLine>?>? GetOrderLinessAsync(int id = -1)
        {
            IEnumerable<OrderLine>? orderLinesFromService = null;

            UseUrl = BaseUrl;
            bool oneOrderLineById = (id > 0);
            if (oneOrderLineById)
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
                        // if asked for 1 orderLine - else asked for all orderLines
                        if (oneOrderLineById)
                        {
                            OrderLine? foundOrderLine = JsonConvert.DeserializeObject<OrderLine>(responseData);
                            if (foundOrderLine != null)
                            {
                                orderLinesFromService = new List<OrderLine> { foundOrderLine };  // Must return list
                            }
                        }
                        else
                        {
                            orderLinesFromService = JsonConvert.DeserializeObject<List<OrderLine>>(responseData);
                        }
                    }
                    else if (serviceResponse.StatusCode == HttpStatusCode.NoContent)
                    {
                        // 204
                        orderLinesFromService = new List<OrderLine>();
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
                orderLinesFromService = null;
            }
            return orderLinesFromService;
        }

    }
}
