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
         * new Valid Product
         * 
         */
        SellerLogic sellerLogic = new(new SellerAccessStub()); //SellerAccessStub, for at kunne lave test uden at skulle bruge DB forbindelse
        ZipCodeCity zipCodeCity = new(1, "9000", "Aalborg");
        PersonPhoneNO phone = new(0, "22482655");
        PersonEmail email = new(0, "morten@ucn.dk");
        Product validSeller = new("Morten", "Christensen", "seller",
                                  "Islandsgade", "9",
                                  zipCodeCity, phone, email,
                                  true, "15348542");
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
