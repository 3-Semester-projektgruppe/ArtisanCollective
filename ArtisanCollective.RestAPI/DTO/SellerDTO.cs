namespace ArtisanCollective.RestAPI.DTO
{
    public class SellerDTO
    {
        public SellerDTO() { }
       /* public SellerDTO(string firstName, string lastName, string phoneNo, string email,
            string streetName, string propertyNo, int zipcodeCityID, string personType, bool hasCvr, string cvr)
        {
            FirstName = firstName;
            LastName = lastName;
            PhoneNo = phoneNo;
            Email = email;
            StreetName = streetName;
            PropertyNo = propertyNo;
            ZipcodeCityID = zipcodeCityID;
            PersonType = personType;
            HasCvr = hasCvr;
            CVR = cvr;

        } */
        /*
        public string CVR { get; set; }

        public bool HasCvr { get; set; }


        public string PersonType { get; set; } = "seller";
        public string FirstName {  get; set; }
        public string LastName { get; set; }
        public string PhoneNo { get; set; }
        public string Email { get; set; }
        public string StreetName { get; set; }
        public string PropertyNo { get; set; }
        public int ZipcodeCityID { get; set; }

        */

        public string PersonType { get; set; }
        public int? ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNo { get; set; }
        public string Email { get; set; }
        public string StreetName { get; set; }
        public string PropertyNO { get; set; }
        public string Zipcode { get; set; }
        public string City { get; set; }
        public bool HasCVR { get; set; }
        public string CVR { get; set; }


    }
}
