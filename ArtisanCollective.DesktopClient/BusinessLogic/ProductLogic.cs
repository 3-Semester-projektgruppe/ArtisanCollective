using ArtisanCollective.DesktopClient.Model;
using ArtisanCollective.WebClient.ServiceAccess;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArtisanCollective.DesktopClient.BusinessLogic
{
    public class ProductLogic
    {
        private readonly IOrderAccess _productAccess;
        public ProductLogic(IConfiguration inConfiguration)
        {
            _productAccess = new ProductAccess(inConfiguration);
        }

        public async Task<IEnumerable<Product>?> GetAllProductsAsync();
        IEnumerable<Product>? foundProducts = null;
        if(_productsAccess != null)
        { foundProducts} = await _productAccess.GetProductsAsynt();

    }
}
