using ArtisanCollective.DataAccess.Model;
using ArtisanCollective.DataAccess.DatabaseAccess;
using ArtisanCollective.DataAccess.Model;
using ArtisanCollective.RestAPI.DTO;
using ArtisanCollective.RestAPI.ModelConvert;

namespace ArtisanCollective.RestAPI.BusinessLogic;

public class ProductLogic : IProductLogic
{
    private readonly IProductAccess _productAccess;

    public ProductLogic(IProductAccess inProductAccess)
    {
        _productAccess = inProductAccess;
        
    }

    public IEnumerable<ProductDTO?> GetAllProducts()
    {
        IEnumerable<Product> allProducts = _productAccess.getAllProducts();
        return ProductDTOConvert.GetProductDTOCollection(allProducts);
    }

    public bool InsertProductToDataBase(Product product)
    {
        return _productAccess.CreateProduct(product) > 0;
    }

    public bool UpdateProduct(Product product)
    {
        throw new NotImplementedException();
    }

    public bool DeleteProductById(int productID)
    {
        throw new NotImplementedException();
    }

    public bool ReduceStock(int productId, int quantity)
    {
        return _productAccess.ReduceStock(productId, quantity);
    }
    public bool CheckStock(int productId, int requestedQuantity)
    {
        Product? product = _productAccess.GetProductById(productId);
        if (product == null) return false;
        return requestedQuantity <= product.Quantity;
    }

    public ProductDTO? GetProductById(int id)
    {
        Product? product = _productAccess.GetProductById(id);
        return ProductDTOConvert.GetProductDTO(product);
    }
}