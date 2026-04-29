using ArtisanCollective.DataAccess.Model;

namespace ArtisanCollective.DataAccess.DatabaseAccess;

public interface IProduct
{
    IEnumerable<Product>? getAllJewelries();
    Product? GetJewelryById(int productId);
    int CreateJewelry(Product productToAdd);
    bool UpdateJewelry(Product productToUpdate);
    bool DeleteJewelryById(int productId);
}