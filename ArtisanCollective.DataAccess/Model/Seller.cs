using ArtisanCollective.DataAccess.Model;
using System.Security.Cryptography.X509Certificates;

namespace ArtisanCollective.DataAccess.Model
{
    public class Seller : Person
        {
            public Seller(string firstName, string lastName, string phoneNO, string email,
                          string streetname, string propertyNO, int zipcodeCityID,bool hasCVR, string CVR)
                : base(firstName, lastName, "seller", streetname, propertyNO, zipcodeCityID)
            {
            this.HasCVR = HasCVR;
            this.CVR = CVR;
        }
        public bool HasCVR { get; set; }
        public string CVR { get; set; }


    }
}