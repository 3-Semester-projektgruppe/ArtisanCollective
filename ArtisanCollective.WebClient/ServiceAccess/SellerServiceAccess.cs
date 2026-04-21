using ArtisanCollective.WebClient.Models;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Net;
using System.Text;
using System.Text.Json;

namespace ArtisanCollective.WebClient.ServiceAccess
{
    public class SellerServiceAccess : ServiceConnection, ISellerAccess
    {
        public SellerServiceAccess(IConfiguration inConfiguration) :
            base(inConfiguration["serviceUrlToUse"])
        { }
        public async Task<IEnumerable<Seller>?>? GetSellerAsync(int id = -1)
        {
            IEnumerable<Seller>? sellersFromService = null;
            UseUrl = BaseUrl + "sellers" + "/";
            bool oneSellerById = (id > 0);
            if (oneSellerById)
            {
                UseUrl += id;
            }
            try
            {
                var serviceResponse = await base.CallServiceGetAsync();
                // if success (200-299)
                if (serviceResponse != null && serviceResponse.IsSuccessStatusCode)
                {
                    // 200 with data returned
                    if (serviceResponse.StatusCode == HttpStatusCode.OK)
                    {
                        string responseData = await serviceResponse.Content.ReadAsStringAsync();
                        //if asked for 1 seller - else asked for all sellers
                        if (oneSellerById)
                        {
                            Seller? foundSeller = JsonConvert.DeserializeObject<Seller>(responseData);
                            if (foundSeller != null)
                            {
                                sellersFromService = new List<Seller> { foundSeller };
                                //Must return list
                            }
                        }
                        else
                        {
                            sellersFromService = JsonConvert.DeserializeObject<List<Seller>>(responseData);
                        }
                    }
                    else if (serviceResponse.StatusCode == HttpStatusCode.NoContent)
                    {
                        //204
                        sellersFromService = new List<Seller>();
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
                sellersFromService = null;
            }
            return sellersFromService;

        }

        public Task<IEnumerable<Seller>?>? GetSellersAsync(int id = -1)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> CreateSellerAsync(Seller seller)
        {

            UseUrl = BaseUrl + "sellers" + "/" + "insertSeller";

            var sellerAsJson = JsonConvert.SerializeObject(seller);
            StringContent content = new StringContent(sellerAsJson, Encoding.UTF8, "application/json");

            try
            {
                var serviceResponse = await CallServicePostAsync(content);
                return serviceResponse != null && serviceResponse.IsSuccessStatusCode;

            }
            catch (Exception ex) 
            {
                return false;
            }


            
            //return null;
        }

    }
}
