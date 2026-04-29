using ArtisanCollective.DataAccess.Model;
using ArtisanCollective.DataAccess.DatabaseAccess;
using ArtisanCollective.DataAccess.Model;
using ArtisanCollective.RestAPI.DTO;
using ArtisanCollective.RestAPI.ModelConvert;

namespace ArtisanCollective.RestAPI.BusinessLogic;

public class ProductLogic : IProductLogic
{
    private readonly ProductAccess _ProductAccess;

    public ProductLogic(IProductAccess inProducrAccess)
    {
        _ProductAccess = inProductAccess;
    }

    public IEnumerable<ProductDTO?>? GetAllProduct()
    {
        IEnumerable<Product>? allProducts = _ProductAccess.getAllProducts();
        return ProductDTOConvert.GetProductDTOCollection(allProducts);
    }

    public ProductDTO? GetProductById(int id)
    {
        Product? Product = _ProcuctAccess.GetProductById(id);
        return ProductDTOConvert.GetProductDTO(Product);
    }

    public bool InsertProductToDataBase(Product product)
    {
        return _productAccess.CreateProduct(product) > 0;
    }

    bool IProductLogic.UpdateJewelry(Product product)
    {
        throw new NotImplementedException();
    }

    public bool DeleteProductById(int productID)
    {
        throw new NotImplementedException();
    }

    public bool UpdateProduct(Product product)
    {
        throw new NotImplementedException();
    }
}