using ArtisanCollective.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArtisanCollective.DataAccess.DatabaseAccess
{
    internal interface IPersonPhoneNOAccess
    {
        IEnumerable<PersonPhoneNO>? GetPersonPhoneNOAll();
        PersonPhoneNO? GetPersonPhoneNOById(int targetId);
  
        bool CreatePersonPhoneNO (PersonPhoneNO personPhoneNOToAdd);
        bool UpdatePersonPhoneNO (PersonPhoneNO personPhoneNOToUpdate);
        bool DeletePersonPhoneNO (int targetId);
    }
}
