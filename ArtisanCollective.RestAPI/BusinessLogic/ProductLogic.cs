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

    //public IEnumerable<ProductDTO?>? GetAllProduct()
    //{
    //    IEnumerable<Product>? allProducts = _productAccess.getAllProducts();
    //    return ProductDTOConvert.GetProductDTOCollection(allProducts);
    //}

    //public ProductDTO? GetProductById(int id)
    //{
    //    Product? Product = _ProductAccess.GetProductById(id);
    //    return ProductDTOConvert.GetProductDTO(Product);
    //}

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
}