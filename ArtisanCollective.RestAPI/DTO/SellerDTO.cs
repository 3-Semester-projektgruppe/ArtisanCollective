namespace ArtisanCollective.RestAPI.DTO
{
    public class SellerDTO
    {
        public SellerDTO(string firstName, string lastName, string phoneNo, string email, string address, int zipcode, string city )
        {
            FirstName = firstName;
            LastName = lastName;
            PhoneNo = phoneNo;
            Email = email;
            Address = address;
            Zipcode = zipcode;
            City = city;
        }



        public string FirstName {  get; set; }
        public string LastName { get; set; }
        public string PhoneNo { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public int Zipcode { get; set; }
        public string City { get; set; }

    }
}
