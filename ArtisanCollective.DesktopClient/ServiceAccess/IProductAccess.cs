using ArtisanCollective.DesktopClient.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArtisanCollective.DesktopClient.ServiceAccess
{
    internal interface IProductAccess
    {
        Task<IEnumerable<Product>?> GetProductsAsync(int id = -1);
    }
}
