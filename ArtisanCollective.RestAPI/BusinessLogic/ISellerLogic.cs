
﻿using ArtisanCollective.RestAPI.DTO;
 using ArtisanCollective.DataAccess.Model;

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


