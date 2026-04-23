namespace ArtisanCollective.Tests;

using ArtisanCollective.DataAccess.DatabaseAccess;
using ArtisanCollective.DataAccess.Model;
using ArtisanCollective.RestAPI.BusinessLogic;
using ArtisanCollective.Tests.DataAccessStubs;


public class SellerLogicTests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void InsertValidSellerTest()
    {
        //Arange
        /*
         * New SellerLogic
         * new Valid Seller
         * 
         */
        SellerLogic sellerLogic = new(new SellerAccessStub()); //SellerAccessStub, for at kunne lave test uden at skulle bruge DB forbindelse
        Seller validSeller = new( "Morten", "Christensen", "seller", "Islandsgade", "9", "9000", "22482655", "10669761@ucn.dk", true, "15348542"); 
        
        
        //Act
        /*
         SellerLogic InsertSellerToDatabase
         */
        bool success = sellerLogic.InsertSellerToDataBase(validSeller);
        
        //Assert
        /*
         * Tjek om seller er blevet tilføjet
         */
        Assert.Equals(success, true);

        /*
         * #TODO
         * Ikke færdig test
         */
    }
}
