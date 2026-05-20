using ArtisanCollective.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArtisanCollective.DataAccess.DatabaseAccess
{
    public interface ICustomerAccess
    {
        IEnumerable<Customer> GetAllCustomers();
        Customer GetCustomerByID(int CustomerID);
    }
}
