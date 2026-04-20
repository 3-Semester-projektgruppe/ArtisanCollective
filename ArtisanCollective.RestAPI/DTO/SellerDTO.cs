namespace ArtisanCollective.RestAPI.DTO
{
    public class SellerDTO
    {
        public SellerDTO(string firstName, string lastName, string phoneNo, string email,
                         string streetName, string propertyNo, int zipcodeCityID)
        {
            FirstName = firstName;
            LastName = lastName;
            PhoneNo = phoneNo;
            Email = email;
            StreetName = streetName;
            PropertyNo = propertyNo;
            ZipcodeCityID = zipcodeCityID;
        
        }



        public string FirstName {  get; set; }
        public string LastName { get; set; }
        public string PhoneNo { get; set; }
        public string Email { get; set; }
        public string StreetName { get; set; }
        public string PropertyNo { get; set; }
        public int ZipcodeCityID { get; set; }
    }
}
