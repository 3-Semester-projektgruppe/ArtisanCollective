using System;
using System.Collections.Generic;
using System.Text;

namespace ArtisanCollective.DataAccess.Model
{
    public abstract class Person
    {
        public Person(string firstName, string lastName, string phoneNO, string email) {
            
            FirstName = firstName;
            LastName = lastName;
            PhoneNO = phoneNO;
            Email = email;
        }
        public int? ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNO { get; set; }
        public string Email { get; set; }
    }
}
