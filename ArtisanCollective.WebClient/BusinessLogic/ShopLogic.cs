using ArtisanCollective.WebClient.Models;
using ArtisanCollective.WebClient.ServiceAccess;

namespace ArtisanCollective.WebClient.BusinessLogic
{
    public class ShopLogic : IShopLogic
    {
        private readonly IProductAccess _productAccess;

        public ShopLogic(IProductAccess productAccess)
        {
            _productAccess = productAccess;
        }

        public async Task<IEnumerable<Product>?> GetAllProductsAsync()
        {
            return await _productAccess.GetProductsAsync() ?? Enumerable.Empty<Product>();
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            IEnumerable<Product>? result = await _productAccess.GetProductsAsync(id);
            return result?.FirstOrDefault();
        }
    }
}