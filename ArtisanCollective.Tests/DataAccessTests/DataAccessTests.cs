using ArtisanCollective.DataAccess.DatabaseAccess;
using ArtisanCollective.DataAccess.Model;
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
            Seller ValidSeller = new("Morten", "Christensen", "seller", "Islandsgade", "9", "9000", "22482655", "10669761@ucn.dk", true, "15348542");

            //Act
            ISellerAccess sellerAccess = new SellerAccessStub(); // or new SellerAccess(<connectionString>) if required
            bool SellerCreated = sellerAccess.CreateSeller(ValidSeller);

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
