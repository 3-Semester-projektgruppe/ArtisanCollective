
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
            Seller sellerToConvert = _SellerAccess.GetSellerByID(id); 

            SellerDTO? sellerToReturn = ModelConvert.SellerDTOConvert.GetSellerDTO(sellerToConvert);

            return sellerToReturn;
        }

        private bool IsValidSeller(Seller sellerToCheck)
        {
            throw new NotImplementedException();
            /*
             * Måske ikke nødvendig, hvis isValid tjekket foregår i webclient
             */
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