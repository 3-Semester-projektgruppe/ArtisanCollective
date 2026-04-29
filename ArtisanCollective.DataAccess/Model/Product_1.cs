using ArtisanCollective.DataAccess.Model;
using System.Security.Cryptography.X509Certificates;

namespace ArtisanCollective.DataAccess.Model
{
    public class Product : Person
    {
       public Product() : base()
        {

        }
        public Product(string firstName, string lastName, string personType, string streetname, string propertyNO, ZipCodeCity zipcodeCity, PersonPhoneNO phoneNO, PersonEmail email, bool hasCVR, string CVR)
            : base(firstName, lastName, "seller", streetname, propertyNO, zipcodeCity, phoneNO, email)
        {
            this.HasCVR = HasCVR;
            this.CVR = CVR;
        }

        public bool HasCVR { get; set; }
        public string CVR { get; set; }
    }
}