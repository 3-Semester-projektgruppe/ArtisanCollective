
﻿using ArtisanCollective.RestAPI.DTO;
using ArtisanCollective.DataAccess.Model;

 namespace ArtisanCollective.RestAPI.BusinessLogic
{
    public interface ISellerLogic
    {
        IEnumerable<SellerDTO?>? GetAllSellers();
        SellerDTO? GetSellerByID(int id);
        bool InsertSellerToDataBase(Seller seller);
    }
}


