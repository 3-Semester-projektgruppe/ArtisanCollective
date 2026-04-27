using System;
using System.Collections.Generic;
using System.Text;
using ArtisanCollective.DataAccess.Model;

namespace ArtisanCollective.DataAccess.DatabaseAccess
{
    //public interface IPersonAccess
    //{


    //    bool CreatePerson(Person personToAdd);

    //    Person GetPersonByID(int id); //Person access fælles interface
   
    //}
    public interface IPersonAccess
    {
        int CreatePerson(Person personToAdd);
        Person GetPersonByID(int id, Person p);
    }
}
