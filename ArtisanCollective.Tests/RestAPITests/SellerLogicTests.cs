namespace ArtisanCollective.Tests;
using ArtisanCollective.DataAccess.Model;

public class SellerLogicTests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void CreateValidSellerTest()
    {
        //Arange
        /*
         * ???
         * Seller ValidSeller = new("Felix", "Mathiassen", "42713051", "felle@fellemanden.com", "Herover 42", 9220, "Aalborg Ø")
         */
        Seller validSeller = SellerLogic.CreateNewSeller("Felix", "Mathiassen", "42713051", "felle@fellemanden.com", "Herover 42", 9220, "Aalborg Ø");
        
        
        //Act
        /*
         * create seller?
         */
        
        //Assert
        /*
         * Tjek om seller er valid?
         */
        Assert.true();
    }
}
