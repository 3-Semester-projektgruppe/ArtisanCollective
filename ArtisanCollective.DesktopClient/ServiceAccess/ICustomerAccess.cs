using ArtisanCollective.DesktopClient.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArtisanCollective.DesktopClient.ServiceAccess
{
    internal interface ICustomerAccess
    {
        Task<IEnumerable<Customer>?> GetCustomersAsync(int id = -1);
    }
}
