using ArtisanCollective.DesktopClient.Model;
using ArtisanCollective.DesktopClient.ServiceAccess;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArtisanCollective.DesktopClient.BusinessLogic
{
    public class ProductLogic
    {
        private readonly IProductAccess _productAccess;
        public ProductLogic(IConfiguration inConfiguration)
        {
            _productAccess = new ProductAccess(inConfiguration);
        }

        public async Task<IEnumerable<Product>?> GetAllProductsAsync()
        {
            IEnumerable<Product>? foundProducts = null;
            if (_productAccess != null)
            {
                foundProducts = await _productAccess.GetProductsAsync();

            }
            return foundProducts;
        }
    }
}
