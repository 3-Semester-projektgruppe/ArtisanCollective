using ArtisanCollective.WebClient.Models;

namespace ArtisanCollective.WebClient.ServiceAccess;

public interface IProductAccess
{
    Task<IEnumerable<Product>?>? GetProductsAsync(int id = -1);
    Task<bool>? CreateProductAsync(Product product);
    Task<bool>? ReduceStockAsync(int productId, int quantity);
    Task<bool>? CheckStockAsync(int productId, int quantity);
    
}