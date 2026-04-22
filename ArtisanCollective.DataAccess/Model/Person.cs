using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace ArtisanCollective.DataAccess.Model
{
    public abstract class Person
    {
        public Person(string firstName, string lastName, string personType, string streetname, string propertyNO, int zipcodeCityID)
        {
            
            FirstName = firstName;
            LastName = lastName;
            PersonType = personType;
            StreetName = streetname;
            PropertyNO = propertyNO;
            ZipcodeCityID = zipcodeCityID;
        }

        public string PersonType { get; set; }

        public int? ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? PhoneNO { get; set; }
        public string? Email { get; set; }
        public string StreetName { get; set; }
        public string? PropertyNO { get; set; }
        public int ZipcodeCityID { get; set; }

    }
}
