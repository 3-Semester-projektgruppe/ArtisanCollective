using ArtisanCollective.Tests;
using System;
using System.Collections.Generic;
using System.Text;
using System.Timers;

namespace ArtisanCollective.DataAccess.DatabaseAccess
{
    internal interface ISellerAccess
    {


        int InsertSellerToDatabase(Seller sellerToAdd);
        IEnumerable<Seller>? GetAllSellers();
        Seller? GetSellerById(int targetId);
        Seller? GetSellerByEmail(string targetUsername);
        
        bool UpdateSeller(Seller sellerToUpdate);
        bool DeleteSellerById(int id);


    }
}
