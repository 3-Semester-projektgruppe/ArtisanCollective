using ArtisanCollective.WebClient.Models;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Net;
using System.Text;

namespace ArtisanCollective.WebClient.ServiceAccess
{
    public class ProductAccess : ServiceConnection, IProductAccess
    {
        public ProductAccess(IConfiguration inConfiguration) :
            base(inConfiguration["ServiceUrlToUse"])
        { }

        public async Task<IEnumerable<Product>?>? GetProductsAsync(int id = -1)
        {
            IEnumerable<Product>? productsFromService = null;
            UseUrl = BaseUrl + "product/";
            bool oneProductById = (id > 0);
            if (oneProductById)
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
                        if (oneProductById)
                        {
                            Product? foundProduct = JsonConvert.DeserializeObject<Product>(responseData);
                            if (foundProduct != null)
                            {
                                productsFromService = new List<Product> { foundProduct };
                            }
                        }
                        else
                        {
                            productsFromService = JsonConvert.DeserializeObject<List<Product>>(responseData);
                        }
                    }
                    else if (serviceResponse.StatusCode == HttpStatusCode.NoContent)
                    {
                        productsFromService = new List<Product>();
                    }
                }
            }
            catch (Exception exc)
            {
                Debug.WriteLine("Error: " + exc.ToString());
            }

            return productsFromService;
        }

        public async Task<bool>? CreateProductAsync(Product product)
        {
            UseUrl = BaseUrl + "product/";
            string productAsJson = JsonConvert.SerializeObject(product);
            StringContent content = new StringContent(productAsJson, Encoding.UTF8, "application/json");

            try
            {
                var serviceResponse = await base.CallServicePostAsync(content);
                return serviceResponse != null && serviceResponse.IsSuccessStatusCode;
            }
            catch (Exception exc)
            {
                Debug.WriteLine("Error: " + exc.ToString());
                return false;
            }
        }
        public async Task<bool>? ReduceStockAsync(int productId, int quantity)
        {
            UseUrl = BaseUrl + $"product/reducestock?productId={productId}&quantity={quantity}";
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

        public async Task<bool>? CheckStockAsync(int productId, int quantity)
        {
            UseUrl = BaseUrl + $"product/checkstock?productId={productId}&quantity={quantity}";
            UseUrl = BaseUrl + $"product/{productId}/stock?quantity={quantity}";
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
    }
}