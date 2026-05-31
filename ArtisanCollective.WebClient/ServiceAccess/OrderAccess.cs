

using ArtisanCollective.WebClient.Models;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Net;
using System.Text;

namespace ArtisanCollective.WebClient.ServiceAccess
{
    public class OrderAccess : ServiceConnection, IOrderAccess
    {
        

        public OrderAccess(IConfiguration inConfiguration):
        
            base(inConfiguration["ServiceUrlToUse"])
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

        public async Task<IEnumerable<Order>?> GetOrdersByCustomerIdAsync(int customerId)
        {
            UseUrl = BaseUrl + $"Order/customer/{customerId}";
            try
            {
                var serviceResponse = await CallServiceGetAsync();
                if (serviceResponse != null && serviceResponse.StatusCode == HttpStatusCode.OK)
                {
                    string data = await serviceResponse.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<Order>>(data);
                }
                if (serviceResponse?.StatusCode == HttpStatusCode.NoContent)
                    return new List<Order>();
            }
            catch (Exception ex) { Debug.WriteLine("GetOrdersByCustomerId fejl: " + ex.Message); }
            return null;
        }

        public async Task<IEnumerable<Order>?> GetOrdersBySellerIdAsync(int sellerId)
        {
            UseUrl = BaseUrl + $"Order/seller/{sellerId}";
            try
            {
                var serviceResponse = await CallServiceGetAsync();
                if (serviceResponse != null && serviceResponse.StatusCode == HttpStatusCode.OK)
                {
                    string data = await serviceResponse.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<Order>>(data);
                }
                if (serviceResponse?.StatusCode == HttpStatusCode.NoContent)
                    return new List<Order>();
            }
            catch (Exception ex) { Debug.WriteLine("GetOrdersBySellerId fejl: " + ex.Message); }
            return null;
        }
    }
}
