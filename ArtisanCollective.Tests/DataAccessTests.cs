using Microsoft.ApplicationInsights.Extensibility.Implementation;

namespace ArtisanCollective.Tests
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
            //Arrange
            Seller ValidSeller = new("Felix", "Mathiassen", "42713051", "felle@fellemanden.com", "Herover 42", 9220, "Aalborg Ø"); 
            
            //Act
            SellerAccess.RegisterUser(ValidSeller);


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
