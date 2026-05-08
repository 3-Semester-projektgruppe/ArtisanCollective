using ArtisanCollective.DataAccess.Model;
using ArtisanCollective.Tests.DataAccessStubs;

namespace ArtisanCollective.Tests.DataAccessTests;

[TestFixture]
public class ProductAccessTest
{
    private ProductAccessStub _productAccessStub;
    
    [SetUp]
    public void Setup()
    {
        _productAccessStub = new ProductAccessStub();
    }

    [Test]
    public void GetAllProducts_ReturnsAllProducts()
    {
        //Act
        IEnumerable<Product>? products = _productAccessStub.getAllProducts();
        // Assert
        Assert.That(products, Is.Not.Null);
        Assert.That(products.Count(), Is.EqualTo(3));
    }
    [Test]
    public void CreateProduct_AddsProductToList()
    {
        // Arrange
        Product newProduct = new Product(4, "Diamanthalskæde", 999.99m, 3);

        // Act
        int newId = _productAccessStub.CreateProduct(newProduct);

        // Assert
        Assert.That(newId, Is.GreaterThan(0));
        Assert.That(_productAccessStub.getAllProducts().Count(), Is.EqualTo(4));
    }

    [Test]
    public void CreateProduct_CannotAddInvalidProductToList()
    {
        // Arrange
        Product invalidProduct = new Product(-4,"Halskæde", 999.99m, -1);

        // Act
        int newId = _productAccessStub.CreateProduct(invalidProduct);

        // Assert
        Assert.That(newId, Is.EqualTo(0));
        Assert.That(_productAccessStub.getAllProducts().Count(), Is.EqualTo(3));
    }
    [Test]
    public void DeleteProduct_RemovesProductFromList()
    {
        // Arrange
        int productIdToDelete = 1;
        // Act
        bool result = _productAccessStub.DeleteProductById(productIdToDelete);
        
        // Assert
        Assert.That(result, Is.True);
        Assert.That(_productAccessStub.getAllProducts().Count(), Is.EqualTo(2));
    }
    [Test]
    public void DeleteProduct_InvalidProductId()
    {
        // Arrange
        int InvalidProductIdToDelete = -1372981371;
        // Act
        bool result = _productAccessStub.DeleteProductById(InvalidProductIdToDelete);
        
        // Assert
        Assert.That(result, Is.False);
        Assert.That(_productAccessStub.getAllProducts().Count(), Is.EqualTo(3));
    }
    
    [Test]
    public void CheckProduct_ChecksIfInvalidNumberOfProductsAreInStock()
    {
        // Arrange
        int productIdToCheck = 2;
        int productQuantity = 555;
        // Act
        bool result = _productAccessStub.CheckStock(productIdToCheck, productQuantity);
        
        //Assert
        Assert.That(result, Is.False);
        Assert.That(_productAccessStub.getAllProducts().Count(), Is.EqualTo(3));
        
    }
    [Test]
    public void CheckProduct_ChecksValidNumberOfProductsAreInStock()
    {
        // Arrange
        int productIdToCheck = 2;
        int productQuantity = 2;
        // Act
        bool result = _productAccessStub.CheckStock(productIdToCheck, productQuantity);
        
        //Assert
        Assert.That(result, Is.True);
        Assert.That(_productAccessStub.getAllProducts().Count(), Is.EqualTo(3));
        
    }
    [Test]
    public void ReduceStock_RemovesProductFromList()
    {
        // Arrange
        int productIdToRemove = 1;
        int productQuantityToRemove = 3;
        // Act
        bool result = _productAccessStub.ReduceStock(productIdToRemove, productQuantityToRemove);
        // Assert
        Assert.That(result, Is.True);
        Assert.That(_productAccessStub.GetProductById(1).Quantity, Is.EqualTo(7));
    }
    [Test]
    public void ReduceStock_CannotRemoveInvalidProductQuantityList()
    {
        // Arrange
        int productIdToRemove = 1;
        int productQuantityToRemove = -13;
        // Act
        bool result = _productAccessStub.ReduceStock(productIdToRemove, productQuantityToRemove);
        // Assert
        Assert.That(result, Is.False);
        Assert.That(_productAccessStub.GetProductById(1).Quantity, Is.EqualTo(10));
    }
    [Test]
    public void UpdateProduct_ProductExists_ReturnsTrue()
    {
        // Arrange
        Product updatedProduct = new Product(1, "Opdateret Sølvring", 399.99m, 15);

        // Act
        bool result = _productAccessStub.UpdateProduct(updatedProduct);

        // Assert
        Assert.That(result, Is.True);
        Assert.That(_productAccessStub.GetProductById(1).ProductName, Is.EqualTo("Opdateret Sølvring"));
        Assert.That(_productAccessStub.GetProductById(1).Price, Is.EqualTo(399.99m));
        Assert.That(_productAccessStub.GetProductById(1).Quantity, Is.EqualTo(15));
    }
    [Test]
    public void UpdateProduct_CannotUpdateInvalidProduct()
    {
        // Arrange
        Product updatedProduct = new Product(1, "Opdateret Sølvring", 0m, 0);

        // Act
        bool result = _productAccessStub.UpdateProduct(updatedProduct);
        
        // Assert
        Assert.That(result, Is.False);
        Assert.That(_productAccessStub.GetProductById(1).ProductName, Is.EqualTo("Sølvring"));
        Assert.That(_productAccessStub.GetProductById(1).Price, Is.EqualTo(299.99m));
        Assert.That(_productAccessStub.GetProductById(1).Quantity, Is.EqualTo(10));
    }
}