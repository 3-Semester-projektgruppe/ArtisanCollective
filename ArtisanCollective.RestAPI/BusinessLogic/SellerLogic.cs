
using ArtisanCollective.DataAccess.DatabaseAccess;
using ArtisanCollective.RestAPI.DTO;
using ArtisanCollective.DataAccess.Model;

namespace ArtisanCollective.RestAPI.BusinessLogic
{
    public class SellerLogic : ISellerLogic
    {
        private readonly ISellerAccess _SellerAccess;
        private readonly IPersonEmailsAccess _PersonEmailAccess; 
        private readonly IPersonPhoneNOAccess _PersonPhoneNOAccess;
        private readonly IZipCodeCityAccess _ZipcodeCityAccess;

        public SellerLogic(ISellerAccess inSellerAccess) //#TODO IPersonPhoneAccess, IZipcodeCityAccess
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

        public SellerDTO? GetSellerDTOByID(int id)
        {

            //Product sellerToConvert = _SellerAccess.GetPersonByID(id); 

            //Product sellerToConvert = (Product)_SellerAccess.GetSellerByID(id); 


            SellerDTO? sellerToReturn = null; //ModelConvert.SellerDTOConvert.GetSellerDTO(sellerToConvert);

            return sellerToReturn;
        }

        private bool IsValidSeller(Product sellerToCheck)
        {
            throw new NotImplementedException();
            /*
             * Måske ikke nødvendig, hvis isValid tjekket foregår i webclient
             */
        }

        public bool InsertSellerToDataBase(Product seller)
        {

            return false;//_SellerAccess.CreatePerson(seller);
        }

        public Product GetSellerByID(int id)
        {
            Product sellerToFind = _SellerAccess.GetSellerByID(id);
            sellerToFind.Email = _PersonEmailAccess.GetPersonEmailById(id);
            sellerToFind.PhoneNO = _PersonPhoneNOAccess.GetPersonPhoneNOById(id);
            sellerToFind.ZipcodeCity = _ZipcodeCityAccess.GetZipCodeCityById(sellerToFind.ZipcodeCity.ZipCodeCityId);
            /* ^
             * | Product objektBuilder?
             * 
             * #TODO
             * 
             * 
             */

            return sellerToFind;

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

    public bool InsertSellerToDataBase(Product seller)
    {
        return SellerAccess.InsertSellerToDatabase(seller);
    }
*/