using ArtisanCollective.DesktopClient.Model;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Linq.Expressions;
using System.Net;
using System.Text;

namespace ArtisanCollective.DesktopClient.ServiceAccess
{
    internal class ProductAccess : ServiceConnection, IProductAccess
    {
        public ProductAccess(IConfiguration inConfiguration) :

            base(inConfiguration["serviceUrlToUse"])
        { }

        public async Task<IEnumerable<Product>?> GetProductsAsync(int id = -1)
        {
            IEnumerable<Product>? productsFromService = null;

            UseUrl = BaseUrl;
            bool oneProductById = (id > 0);
            if (oneProductById)
            {
                UseUrl += id;
            }
            try
            {
                var serviceResponse = await base.CallServiceGetAsync();
                //is success (200-299)
                if (serviceResponse != null && serviceResponse.IsSuccessStatusCode)
                {
                    //200 with data returned
                    if (serviceResponse.StatusCode == HttpStatusCode.OK)
                    {
                        string responseData = await serviceResponse.Content.ReadAsStringAsync();
                        // if asked for 1 product - else asked for all products
                        {
                            if (oneProductById)
                            {
                                Product? foundProduct = JsonConvert.DeserializeObject<Product>(responseData);
                                if (foundProduct != null)
                                {
                                    productsFromService = new List<Product> { foundProduct }; // Must return list
                                }
                            }
                            else
                            {
                                productsFromService = JsonConvert.DeserializeObject<List<Product>>(responseData);
                            }
                        }

                    }
                    else if (serviceResponse.StatusCode == HttpStatusCode.NoContent)
                    {
                        // 204
                        productsFromService = new List<Product>();
                    }
                }
                else
                {
                    Debug.WriteLine("Error: HTTO statuscode not in 200-Renge");
                }

            }
            catch (Exception exc)
            {
                Debug.WriteLine("Error: " + exc.ToString());
                productsFromService = null;
            }
            return productsFromService;
        }
    }

    
}
