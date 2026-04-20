
﻿using ArtisanCollective.RestAPI.DTO;
 using ArtisanCollective.Tests;

 namespace ArtisanCollective.RestAPI.BusinessLogic
{
    public interface ISellerLogic
    {
        IEnumerable<SellerDTO?>? GetAllSellers();
        SellerDTO? GetSellerByID(int id);
        bool InsertSellerToDataBase(Seller seller);
    }
}


