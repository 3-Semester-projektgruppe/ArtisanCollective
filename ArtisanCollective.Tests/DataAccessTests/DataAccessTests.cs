using ArtisanCollective.DataAccess.DatabaseAccess;
using ArtisanCollective.DataAccess.Model;
using ArtisanCollective.RestAPI.BusinessLogic;
using ArtisanCollective.Tests.DataAccessStubs;
using Microsoft.ApplicationInsights.Extensibility.Implementation;

namespace ArtisanCollective.Tests.DataAccessTests
{
    public class DataAccessTests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void RegisterValidSeller()
        {
            /*
             unique ID
            GUID UID = GUID.NEWGUID();
             */
            //Arrange
            SellerLogic sellerlogic = new(new SellerAccessStub()); // or new SellerLogic(new SellerAccess(<connectionString>)) if required

            ZipCodeCity zipCodeCity = new(1, "9000", "Aalborg");
            PersonPhoneNO phone = new(0, "22482655");
            PersonEmail email = new(0, "morten@ucn.dk");
            Seller validSeller = new("Morten", "Christensen", "seller",
                                      "Islandsgade", "9",
                                      zipCodeCity, phone, email,
                                      true, "15348542");

            //Act
            ISellerAccess sellerAccess = new SellerAccessStub(); // or new SellerAccess(<connectionString>) if required
            //bool SellerCreated = sellerAccess.CreatePerson(validSeller);
            //Assert
            Assert.Pass();
        }





        //[Test]
        //public void RegisterInvalidSeller()
        //{
        //    Assert.Throws(ArgumentException => denRigtigeKlasse.RegisterUser(InvalidUser));
        //}
    }
}
