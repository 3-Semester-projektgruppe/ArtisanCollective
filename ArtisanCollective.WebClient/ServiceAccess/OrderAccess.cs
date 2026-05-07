

using ArtisanCollective.WebClient.Models;
using Newtonsoft.Json;
using System.Text;

namespace ArtisanCollective.WebClient.ServiceAccess
{
    public class OrderAccess : ServiceConnection, IOrderAccess
    {
        

        public OrderAccess(IConfiguration inConfiguration):
        
            base(inConfiguration["serviceUrlToUse"])
        { }

        public async Task<bool> CreateOrderAsync(Order orderToSave)
        {
            bool savedOk = false;
            UseUrl = BaseUrl + "order" + "/";
            try
            {
                var json = JsonConvert.SerializeObject(orderToSave);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var serviceResponse = await CallServicePostAsync(content);
                if(serviceResponse != null && serviceResponse.IsSuccessStatusCode)
                {
                    savedOk = true;
                }
            }
            catch
            {
                savedOk = false;
            }
            return savedOk;
        }
    }
}
