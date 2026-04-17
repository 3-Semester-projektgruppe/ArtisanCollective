
﻿using ArtisanCollective.RestAPI.DTO;
 using ArtisanCollective.Tests;

 namespace ArtisanCollective.RestAPI.BusinessLogic
{
    public interface ISellerLogic
    {
        IEnumerable<SellerDTO?>? GetAllSellers();
        SellerDTO? GetSellerByID(int id);
        int Add(SellerDTO SellerToAdd);
        bool InsertSellerToDataBase(Seller seller);
    }
}


