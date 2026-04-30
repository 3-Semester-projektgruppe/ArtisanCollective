using ArtisanCollective.DataAccess.Model;
using ArtisanCollective.RestAPI.DTO;

namespace ArtisanCollective.RestAPI.BusinessLogic;

public interface IProductLogic
{
    //IEnumerable<ProductDTO?>? GetAllProduct();
    //ProductDTO? GetProductById(int id);
    bool InsertProductToDataBase(Product product);
    bool UpdateProduct(Product product);
    bool DeleteProductById(int productId);
    IEnumerable<Product> GetAllProducts();
}