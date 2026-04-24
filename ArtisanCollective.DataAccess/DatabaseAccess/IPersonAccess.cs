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
    public interface IPersonAccess<T>
    {
        bool CreatePerson(T personToAdd);
        T GetPersonById(int id);
    }
}
