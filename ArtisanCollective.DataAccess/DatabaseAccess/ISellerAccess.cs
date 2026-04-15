using ArtisanCollective.Tests;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArtisanCollective.DataAccess.DatabaseAccess
{
    internal interface ISellerAccess
    {


        int InsertSellerToDatabase(Seller sellerToAdd);
   
    }
}
