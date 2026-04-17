using ArtisanCollective.DataAccess.DatabaseAccess;
using ArtisanCollective.Tests;

namespace ArtisanCollective.RestAPI.BusinessLogic;

public interface ISellerLogic
{
    bool InsertSellerToDataBase(Seller seller);
    
}