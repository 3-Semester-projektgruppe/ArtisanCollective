using ArtisanCollective.DataAccess.DatabaseAccess;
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
}