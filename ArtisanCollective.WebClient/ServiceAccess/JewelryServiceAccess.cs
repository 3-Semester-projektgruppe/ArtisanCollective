using ArtisanCollective.WebClient.Models;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Net;
namespace ArtisanCollective.WebClient.ServiceAccess;

public class JewelryServiceAccess : ServiceConnection, IJewelryAccess
{
    public JewelryServiceAccess(IConfiguration inConfiguration) :
        base(inConfiguration["serviceUrlToUse"])
    { }

    public async Task<IEnumerable<Jewelry>?>? GetJewelryAsync(int id = -1)
    {
        IEnumerable<Jewelry>? jewelryFromService = null;
        UseUrl = BaseUrl + "jewelry" + "/";
        bool oneJewelryById = (id > 0);
        if (oneJewelryById)
        {
            UseUrl += id;
        }

        try
        {
            var serviceResponse = await base.CallServiceGetAsync();
            if (serviceResponse != null && serviceResponse.IsSuccessStatusCode)
            {
                if (serviceResponse.StatusCode == HttpStatusCode.OK)
                {
                    string responseData = await serviceResponse.Content.ReadAsStringAsync();
                    if (oneJewelryById)
                    {
                        Jewelry? foundJewelry = JsonConvert.DeserializeObject<Jewelry>(responseData);
                        if (foundJewelry != null)
                        {
                            jewelryFromService = new List<Jewelry> { foundJewelry };
                        }
                    }
                    else
                    {
                        jewelryFromService = JsonConvert.DeserializeObject<List<Jewelry>>(responseData);
                    }
                }
                else if (serviceResponse.StatusCode == HttpStatusCode.NoContent)
                {
                    jewelryFromService = new List<Jewelry>();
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
            jewelryFromService = null;
        }

        return jewelryFromService;
    }
    public async Task<bool>? CheckStockAsync(int jewelryId, int quantity)
    {
        UseUrl = BaseUrl + $"jewelry/checkstock/{jewelryId}?quantity={quantity}";
        try
        {
            var serviceResponse = await base.CallServiceGetAsync();
            if (serviceResponse != null && serviceResponse.IsSuccessStatusCode)
            {
                string responseData = await serviceResponse.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<bool>(responseData);
            }
            return false;
        }
        catch (Exception exc)
        {
            Debug.WriteLine("Error: " + exc.ToString());
            return false;
        }
    }
    public async Task<bool>? ReduceStockAsync(int jewelryId, int quantity)
    {
        UseUrl = BaseUrl + $"jewelry/reducestock?jewelryId={jewelryId}&quantity={quantity}";
        try
        {
            var serviceResponse = await base.CallServicePostAsync(null);
            if (serviceResponse != null && serviceResponse.IsSuccessStatusCode)
            {
                string responseData = await serviceResponse.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<bool>(responseData);
            }
            return false;
        }
        catch (Exception exc)
        {
            Debug.WriteLine("Error: " + exc.ToString());
            return false;
        }
    }
}
