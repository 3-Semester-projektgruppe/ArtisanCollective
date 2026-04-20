
using ArtisanCollective.DataAccess.DatabaseAccess;
using ArtisanCollective.RestAPI.DTO;
using ArtisanCollective.DataAccess.Model;

namespace ArtisanCollective.RestAPI.BusinessLogic
{
    public class SellerLogic : ISellerLogic
    {
        private readonly ISellerAccess _SellerAccess;

        public SellerLogic(ISellerAccess inSellerAccess)
        {
            _SellerAccess = inSellerAccess;
        }

        public int Add(SellerDTO SellerToAdd)
        {
            throw new NotImplementedException();
            /*
             * SellerDTO -> Seller,
             * if IsValidSeller(Seller)
             *      _SellerAccess.InsertSellerIntoDatabase(seller)
             *
             * return numOfRowsAdded (1)
             *
             * SellerDTO
             * if IsValidSeller(SellerDTO)
             *      _SellerAccess.InsertSellerIntoDatabase(seller eller SellerDTO?!?!)
             *
             * return numOfRowsAdded (1)
             */

        }

        public IEnumerable<SellerDTO?>? GetAllSellers()
        {
            throw new NotImplementedException();
            /*
             * collection?? = _SellerAccess.GetAllSellers()
             * return collection????
             */


        }

        public SellerDTO? GetSellerByID(int id)
        {
            throw new NotImplementedException();
        }

        private bool IsValidSeller(Seller sellerToCheck)
        {
            throw new NotImplementedException();
        }

        public bool InsertSellerToDataBase(Seller seller)
        {
            return _SellerAccess.InsertSellerToDatabase(seller);
        }
    }
}
/*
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
*/