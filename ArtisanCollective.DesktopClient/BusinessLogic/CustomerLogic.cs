using ArtisanCollective.DesktopClient.Model;
using ArtisanCollective.DesktopClient.ServiceAccess;
using Microsoft.Extensions.Configuration;
using System;


namespace ArtisanCollective.DesktopClient.BusinessLogic
{
    public class CustomerLogic
    {
        private readonly ICustomerAccess _customerAccess;

        public CustomerLogic()
        { }

        public CustomerLogic(IConfiguration inConfiguration)
        {
            _customerAccess = new CustomerAccess(inConfiguration);
        }

        public async Task<IEnumerable<Customer>?> GetAllCustomersAsync()
        {
            IEnumerable<Customer>? foundCustomers = null;
            if (_customerAccess != null)
            {
                foundCustomers = await _customerAccess.GetAllCustomersAsync();
            }
            return foundCustomers;
        }
    }
}
