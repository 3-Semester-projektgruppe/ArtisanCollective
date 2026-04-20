using ArtisanCollective.DataAccess.Model;

namespace ArtisanCollective.DataAccess.Model
{
    public class Seller : Person
    {
        public Seller(string firstName, string lastName, string phoneNO, string email, string address, int zipcode, string city) 
                       : base(firstName, lastName, phoneNO, email)
        { 
            Address = address;
            Zipcode = zipcode;
            City = city;
        }


        public string Address { get; set; }
        public int Zipcode { get; set; }
        public string City { get; set; }
    }
}