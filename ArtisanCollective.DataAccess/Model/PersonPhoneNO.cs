using System;
using System.Collections.Generic;
using System.Text;

namespace ArtisanCollective.DataAccess.Model
{
    public class PersonPhoneNO
    {
        public PersonPhoneNO()
        {
        }

        public PersonPhoneNO(int personId, string phoneNO)
        {
            PersonId = personId;
            PhoneNO = phoneNO;
        }

        public int PersonId { get; set; }
        public string PhoneNO { get; set; }
    }
}
