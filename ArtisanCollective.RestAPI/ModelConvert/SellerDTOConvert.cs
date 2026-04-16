using ArtisanCollective.RestAPI.DTO;

namespace ArtisanCollective.RestAPI.ModelConvert
{
    public class SellerDTOConvert
    {

        public static List<SellerDTO?>? GetSellerDTOCollection(IEnumerable<Seller> inSellers)
        {
            List<SellerDTO> sellerDTOList = null;
            throw new NotImplementedException();
        }




        public static SellerDTO? GetSellerDTO(Seller inSeller)
        {
            SellerDTO sellerDTO = null;
            if (inSeller != null)
            {
                sellerDTO = new(inSeller.FirstName, inSeller.LastName, inSeller.PhoneNo, inSeller.Email, inSeller.Address, inSeller.Zipcode, inSeller.City);
            }
            return sellerDTO;
        }
    }
}
