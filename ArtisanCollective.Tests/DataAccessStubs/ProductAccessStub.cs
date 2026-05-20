using ArtisanCollective.DataAccess.DatabaseAccess;
using ArtisanCollective.DataAccess.Model;

namespace ArtisanCollective.Tests.DataAccessStubs;

public class ProductAccessStub : IProductAccess
{
    private List<Product> _products = new List<Product>
    {
        new Product(1, "Sølvring", 299.99M, 10),
        new Product(2, "Guldøreringe", 499.99M, 5),
        new Product(3, "Perlearmbånd", 199.99M, 8)
    };

    public IEnumerable<Product>? getAllProducts()
    {
        return _products;
    }

    public Product? GetProductById(int productId)
    {
        return _products.FirstOrDefault(p => p.ProductID == productId);
    }

    public int CreateProduct(Product productToAdd)
    {
        if (productToAdd.ProductID <= 0 || productToAdd.Quantity <= 0)
            return 0;
        productToAdd.ProductID = _products.Count + 1;
        _products.Add(productToAdd);
        return productToAdd.ProductID ?? 0;
    }

    public bool UpdateProduct(Product productToUpdate)
    { 
        Product? existingProduct = _products.FirstOrDefault(p => p.ProductID == productToUpdate.ProductID);
        if (productToUpdate.Price <= 0 || productToUpdate.Quantity <= 0)
            return false;
        if (existingProduct != null)
        {
            existingProduct.ProductName = productToUpdate.ProductName;
            existingProduct.Price = productToUpdate.Price;
            existingProduct.Quantity = productToUpdate.Quantity;
            return true;
        }
        return false;
    }

    public bool DeleteProductById(int productId)
    {
        Product? productToDelete = _products.FirstOrDefault(p => p.ProductID == productId);
        if (productToDelete != null)
        {
            _products.Remove(productToDelete);
            return true;
        }

        return false;
    }

    public bool ReduceStock(int productId, int quantity)
    {
        if (quantity <= 0) return false;
    
        Product? product = _products.FirstOrDefault(p => p.ProductID == productId && p.Quantity >= quantity);
        if (product != null)
        {
            product.Quantity -= quantity;
            return true;
        }
        return false;
    }

    public bool CheckStock(int productId, int quantity)
    {
        Product? productToCheck = _products.FirstOrDefault(p => p.ProductID == productId && p.Quantity >= quantity);
        if (productToCheck != null)
        {
            return true;
        }
        return false;
    }
   
}
