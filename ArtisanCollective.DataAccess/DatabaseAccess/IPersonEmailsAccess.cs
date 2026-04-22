using System;
using System.Collections.Generic;
using System.Text;

namespace ArtisanCollective.DataAccess.DatabaseAccess
{
    internal interface IPersonEmailsAccess
    {
        IEnumerable<PersonEmailAccess>? GetPersonEmailsAll();
        PersonEmailAccess? GetPersonEmailById(int targetId);
        bool CreatePersonEmail(PersonEmailAccess personEmailToAdd);
        bool UpdatePersonEmail(PersonEmailAccess personEmailToUpdate);
        bool DeletePersonEmailById(int targetId);
    }
}
