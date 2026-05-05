using ArtisanCollective.DataAccess.Model;

namespace ArtisanCollective.DataAccess.DatabaseAccess;

public interface IProductAccess
{
    IEnumerable<Product>? getAllProducts();
    Product? GetProductById(int productId);
    int CreateProduct(Product productToAdd);
    bool UpdateProduct(Product productToUpdate);
    bool DeleteProductById(int productId);
    bool ReduceStock(int productId, int quantity);
    bool CheckStock(int productId, int quantity);

}