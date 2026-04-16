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
            Seller ValidSeller = new("Felix", "Mathiassen", "42713051", "felle@fellemanden.com", "Herover 42", 9220, "Aalborg Ø"); 
            
            //Act
            SellerAccess.RegisterUser(ValidSeller); // + UID
            

            //Assert
            //readbyemail
            Assert.Pass(); //Assert UID
        }





        //[Test]
        //public void RegisterInvalidSeller()
        //{
        //    Assert.Throws(ArgumentException => denRigtigeKlasse.RegisterUser(InvalidUser));
        //}
    }
}
