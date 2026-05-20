using ArtisanCollective.WebClient.Models;
using ArtisanCollective.WebClient.ServiceAccess;

namespace ArtisanCollective.WebClient.BusinessLogic;

public class ProductLogic : IProductLogic
{
    private readonly IProductAccess _productAccess;
    public ProductLogic(IConfiguration inConfiguration)
    {
        _productAccess= new ProductAccess(inConfiguration);
    }
    
    public async Task<bool?> CreateProductsAsync(Product? product)
    {
        bool wasOk = false;
        if (product != null) { 
            await _productAccess.CreateProductAsync(product);
        }

        return wasOk;
            
    }

    public Task<bool>? ReduceStockAsync(int productId, int quantity)
    {
        return _productAccess.ReduceStockAsync(productId, quantity);
    }

    public Task<bool>? CheckStockAsync(int productId, int quantity)
    {
        return _productAccess.CheckStockAsync(productId, quantity);
    }
    public async Task<IEnumerable<Product>?> GetProductsAsync()
    {
        IEnumerable<Product>? foundProducts = null;
        if (_productAccess != null)
        {
            foundProducts = await _productAccess.GetProductsAsync();
        }
        return foundProducts;
    }
}