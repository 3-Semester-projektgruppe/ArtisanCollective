using ArtisanCollective.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArtisanCollective.DataAccess.DatabaseAccess
{
    internal class PersonPhoneNoAccess : IPersonPhoneNOAccess
    {
        public int CreatePersonPhoneNO(PersonPhoneNO personPhoneNOToAdd)
        {
            throw new NotImplementedException();
        }

        public bool DeletePersonPhoneNO(int targetId)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<PersonPhoneNO>? GetPersonPhoneNOAll()
        {
            throw new NotImplementedException();
        }

        public PersonPhoneNO? GetPersonPhoneNOById(int targetId)
        {
            throw new NotImplementedException();
        }

        public bool UpdatePersonPhoneNO(PersonPhoneNO personPhoneNOToUpdate)
        {
            throw new NotImplementedException();
        }
    }
}
