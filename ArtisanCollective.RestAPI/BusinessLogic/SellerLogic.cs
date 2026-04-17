using ArtisanCollective.DataAccess.DatabaseAccess;
using ArtisanCollective.Tests;

namespace ArtisanCollective.RestAPI.BusinessLogic;

public class SellerLogic : ISellerLogic
{
    private readonly ISellerAccess SellerAccess;
    public SellerLogic(ISellerAccess sellerAccess)
    {
        this.SellerAccess = sellerAccess;
    }

    public bool InsertSellerToDataBase(Seller seller)
    {
        return SellerAccess.InsertSellerToDatabase(seller);
    }
    
}
