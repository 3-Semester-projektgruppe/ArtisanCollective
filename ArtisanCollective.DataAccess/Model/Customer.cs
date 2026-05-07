using System;
using System.Collections.Generic;
using System.Text;

namespace ArtisanCollective.DataAccess.Model
{
    public class Customer
    {
        public Customer() { }
        public int CustomerID { get; set; }
        public string? Email { get; set; }
        public string? PhoneNO { get; set; }
        public string? Address { get; set; }
        public string? Zipcode { get; set; }
        public string? City { get; set; }
    }
}
