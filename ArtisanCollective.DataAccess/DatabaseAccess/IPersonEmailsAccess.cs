using ArtisanCollective.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArtisanCollective.DataAccess.DatabaseAccess
{
    internal interface IPersonEmailsAccess
    {
        IEnumerable<PersonEmail>? GetPersonEmailsAll();
        PersonEmail? GetPersonEmailById(int targetId);
        int CreatePersonEmail(PersonEmail personEmailToAdd);
        bool UpdatePersonEmail(PersonEmail personEmailToUpdate);
        bool DeletePersonEmailById(int targetId);
    }
}
