using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ArtisanCollective.WebClient.Models
{
    public class Seller
    {
        public Seller() { }       
       
        public Seller(string firstName, string lastName, string phoneNo, string email, string streetName, string houseNo, int zipcode, string city, bool hasCVR, int cVR, string password, string confirmPassword, bool acceptTermsOfUse, bool acceptPrivacyTerms)
        {
            FirstName = firstName;
            LastName = lastName;
            PhoneNo = phoneNo;
            Email = email;
            StreetName = streetName;
            HouseNo = houseNo;
            Zipcode = zipcode;
            City = city;
            HasCVR = hasCVR;
            CVR = cVR;
            Password = password;
            ConfirmPassword = confirmPassword;
            AcceptTermsOfUse = acceptTermsOfUse;
            AcceptPrivacyTerms = acceptPrivacyTerms;
        }

        //TODO
        //Skal bruges senere - jeg er lidt i tvivl om hvorvidt alle parametrene skal med
        //public Seller(int id, string firstName, string lastName, string phoneNo, string email, string streetName, string houseNo, int zipcode, string city, bool hasCVR, int cVR, string password, string confirmPassword, bool acceptTermsOfUse, bool acceptPrivacyTerms)
        //    : this (firstName, lastName, phoneNo, email, streetName, houseNo, zipcode, city, hasCVR, cVR, password, confirmPassword, acceptTermsOfUse, acceptPrivacyTerms)
        //{
        //    Id = id;  
        //}

        public int Id { get; set; } // SKal bruges i edit og delete

        [Required]
        [DisplayName("Fornavn")]
        public string FirstName { get; set; }

        [Required]
        [DisplayName("Efternavn")]
        public string LastName { get; set; }

        [Required]
        [DisplayName("Telefon nr.")]
        public string PhoneNo { get; set; }

        [Required]
        [EmailAddress] // Reference: https://www.w3tutorials.net/blog/email-model-validation-with-dataannotations-and-datatype/
        //TODO : Tjek om _Layout indeholder de nødvendige validation scripts
        //TODO : HUSK ModelState.IsValid i Controller - se Jakob: BlogSharp
        public string Email { get; set; }

        [Required]
        [DisplayName("Gadenavn")]
        public string StreetName { get; set; }

        [Required]
        [DisplayName("Husnummer")]
        public string HouseNo { get; set; }

        [Required]
        [DisplayName("Postnummer")]
        public int Zipcode { get; set; }

        [Required]
        [DisplayName("By")]
        public string City { get; set; }

       
        [DisplayName("Har CVR")]
        public bool HasCVR { get; set; }

        public int CVR { get; set; }

       // [Required]
        public string Password { get; set; }

        
        //[Required]
        [DisplayName("Gentag Password")]
        public string ConfirmPassword { get; set; }

        [Required]
        [DisplayName("Godkend terms of use")]
        public bool AcceptTermsOfUse { get; set; }

        [Required]
        [DisplayName("Godkend privatlivsbetingelser")]
        public bool AcceptPrivacyTerms { get; set; }

    }
}
