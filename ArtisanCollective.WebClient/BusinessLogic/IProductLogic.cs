using ArtisanCollective.WebClient.Models;

namespace ArtisanCollective.WebClient.BusinessLogic;

public interface IProductLogic
{
    Task<bool?> CreateProductsAsync(Product? product);
    Task<bool>? ReduceStockAsync(int productId, int quantity);
    Task<bool> CheckStockAsync(int productId, int quantity);
    Task<IEnumerable<Product>?> GetProductsAsync();




}