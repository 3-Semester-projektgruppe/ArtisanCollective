using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace ArtisanCollective.DataAccess.Model
{
    public abstract class Person
    {
        public Person() { }
        public Person(string firstName, string lastName, string personType, string streetname, string propertyNO, ZipCodeCity zipcodeCity, PersonPhoneNO phoneNo, PersonEmail email)
        {
            
            FirstName = firstName;
            LastName = lastName;
            PersonType = personType;
            StreetName = streetname;
            PropertyNO = propertyNO;
            ZipcodeCity = zipcodeCity;
            PhoneNO = phoneNo;
            Email = email;
        }

        public string PersonType { get; set; }

        public int? ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public PersonPhoneNO? PhoneNO { get; set; }
        public PersonEmail? Email { get; set; }
        public string StreetName { get; set; }
        public string? PropertyNO { get; set; }
        public ZipCodeCity ZipcodeCity { get; set; }

    }
}
