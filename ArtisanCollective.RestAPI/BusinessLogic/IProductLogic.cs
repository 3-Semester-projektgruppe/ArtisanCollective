using ArtisanCollective.DataAccess.Model;
using ArtisanCollective.RestAPI.DTO;

namespace ArtisanCollective.RestAPI.BusinessLogic;

public interface IProductLogic
{
    IEnumerable<ProductDTO?>? GetAllProducts();
    ProductDTO? GetProductById(int id);
    bool InsertProductToDataBase(Product product);
    bool UpdateProduct(Product product);
    bool DeleteProductById(int productId);
    bool ReduceStock(int productId, int requestedQuantity);
    bool CheckStock(int jewelryId, int requestedQuantity);
   
}