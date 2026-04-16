using System.ComponentModel;

namespace ArtisanCollective.WebClient.Models
{
    public class SellerModel
    {
        public SellerModel(string firstName, string lastName, string phoneNo, string email, string address, int zipcode, string city, string password, string confirmPassword, bool acceptTermsOfUse, bool acceptPrivacyTerms)
        {
            FirstName = firstName;
            LastName = lastName;
            PhoneNo = phoneNo;
            Email = email;
            Address = address;
            Zipcode = zipcode;
            City = city;
            Password = password;
            ConfirmPassword = confirmPassword;
            AcceptTermsOfUse = acceptTermsOfUse;
            AcceptPrivacyTerms = acceptPrivacyTerms;
        }


        [DisplayName("Fornavn")]
        public string FirstName { get; set; }

        [DisplayName("Efternavn")]
        public string LastName { get; set; }

        [DisplayName("Telefonnr.")]
        public string PhoneNo { get; set; }

        public string Email { get; set; }

        [DisplayName("Adresse")]
        public string Address { get; set; }

        [DisplayName("Postnummer")]
        public int Zipcode { get; set; }

        [DisplayName("By")]
        public string City { get; set; }
        public string Password { get; set; }

        [DisplayName("Gentag Password")]
        public string ConfirmPassword { get; set; }

        [DisplayName("Godkend terms of use")]
        public bool AcceptTermsOfUse { get; set; }

        [DisplayName("Godkend privatlivsbetingelser")]
        public bool AcceptPrivacyTerms { get; set; }

    }
}
