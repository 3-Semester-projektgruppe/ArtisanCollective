using System;
using System.Collections.Generic;
using System.Text;
using ArtisanCollective.DataAccess.Model;

namespace ArtisanCollective.DataAccess.DatabaseAccess
{
    internal class PersonAccessBase
    {
        private readonly string _InsertPersonSql;
        private readonly string _GetPersonSql;

        public Person GetPersonByID(int id) { return null; }
        public int InsertPerson() { return 0; }


    }
}
