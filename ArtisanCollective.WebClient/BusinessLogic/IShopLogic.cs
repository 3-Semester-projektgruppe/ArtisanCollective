using ArtisanCollective.WebClient.Models;

namespace ArtisanCollective.WebClient.BusinessLogic;

public interface IShopLogic
{
    Task<IEnumerable<Product>?> GetAllProductsAsync();
    Task<Product?> GetProductByIdAsync(int id);
}