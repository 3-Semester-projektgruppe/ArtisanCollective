using System;
using System.Collections.Generic;
using System.Text;
using ArtisanCollective.DataAccess.Model;

namespace ArtisanCollective.DataAccess.DatabaseAccess
{
    public interface ISellerAccess
    {


        bool InsertSellerToDatabase(Seller sellerToAdd);

        Seller GetSellerByID(int id);
   
    }
}
