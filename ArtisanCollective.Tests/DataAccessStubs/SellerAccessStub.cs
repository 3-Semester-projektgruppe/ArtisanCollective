using ArtisanCollective.DataAccess.DatabaseAccess;
using System;
using System.Collections.Generic;
using System.Text;
using ArtisanCollective.DataAccess.Model;

namespace ArtisanCollective.Tests.DataAccessStubs
{
    internal class SellerAccessStub : IPersonAccess
    {
        public bool InsertSellerToDatabase(Product sellerToAdd)
        {
            throw new NotImplementedException();
        }

        public Product GetSellerByID(int id)
        {
            throw new NotImplementedException();
        }

        public bool CreatePerson(Product sellerToAdd)
        {
            throw new NotImplementedException();
        }
    }
}
