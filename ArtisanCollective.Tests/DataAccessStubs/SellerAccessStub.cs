using ArtisanCollective.DataAccess.DatabaseAccess;
using System;
using System.Collections.Generic;
using System.Text;
using ArtisanCollective.DataAccess.Model;

namespace ArtisanCollective.Tests.DataAccessStubs
{
    internal class SellerAccessStub : ISellerAccess
    {
        public bool InsertSellerToDatabase(Seller sellerToAdd)
        {
            throw new NotImplementedException();
        }

        public Seller GetSellerByID(int id)
        {
            throw new NotImplementedException();
        }

        public bool CreatePerson(Seller sellerToAdd)
        {
            throw new NotImplementedException();
        }
    }
}
