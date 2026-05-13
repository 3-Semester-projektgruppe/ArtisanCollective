using ArtisanCollective.DesktopClient.Model;
using ArtisanCollective.WebClient.ServiceAccess;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Text;

namespace ArtisanCollective.DesktopClient.ServiceAccess
{
    
        public class CustomerAccess : ServiceConnection, ICustomerAccess
        {


            public CustomerAccess(IConfiguration inConfiguration) :

                base(inConfiguration["serviceUrlToUse"])// enten appconfig eller public CustomerAccess() = base( "hhps://localhost - vi tager baseurl'en fra vores kørrende service" )
            { }


            public async Task<IEnumerable<Customer>?>? GetCustomersAsync(int id = -1)
            {
                IEnumerable<Customer>? customersFromService = null;

                UseUrl = BaseUrl;
                bool oneCustomerById = (id > 0);
                if (oneCustomerById)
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
                            // if asked for 1 customer - else asked for all customers
                            if (oneCustomerById)
                            {
                                Customer? foundCustomer = JsonConvert.DeserializeObject<Customer>(responseData);
                                if (foundCustomer != null)
                                {
                                    customersFromService = new List<Customer> { foundCustomer };  // Must return list
                                }
                            }
                            else
                            {
                                customersFromService = JsonConvert.DeserializeObject<List<Customer>>(responseData);
                            }
                        }
                        else if (serviceResponse.StatusCode == HttpStatusCode.NoContent)
                        {
                            // 204
                            customersFromService = new List<Customer>();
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
                    customersFromService = null;
                }
                return customersFromService;
            }

        }
    }

