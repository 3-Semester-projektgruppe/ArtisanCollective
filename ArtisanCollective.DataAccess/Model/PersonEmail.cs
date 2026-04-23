using System;
using System.Collections.Generic;
using System.Text;

namespace ArtisanCollective.DataAccess.Model
{
    public class PersonEmail
    {
        public PersonEmail() { }
        public PersonEmail(int personId, string email)
        {
            PersonId = personId;
            Email = email;
        }

        public int PersonId { get; set; }
        public string Email { get; set; }
    }
}
