using ArtisanCollective.RestAPI.DTO;
using ArtisanCollective.DataAccess;
using ArtisanCollective.DataAccess.Model;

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
                sellerDTO = new(inSeller.FirstName, inSeller.LastName, inSeller.PhoneNO, inSeller.Email, inSeller.StreetName, inSeller.PropertyNO, inSeller.ZipcodeCityID, "seller",inSeller.HasCVR, inSeller.CVR);
            }
            return sellerDTO;
        }
        public static Seller? GetSeller(SellerDTO inSellerDTO) // Tager En seller fra frontend laver det om til et objekt så det kan sendes til database
        {
            Seller seller = null;
            if (inSellerDTO != null)
            {
                seller = new Seller(
                    inSellerDTO.FirstName,
                    inSellerDTO.LastName,
                    inSellerDTO.PhoneNo,
                    inSellerDTO.Email,
                    inSellerDTO.StreetName,
                    inSellerDTO.PropertyNo,
                    inSellerDTO.ZipcodeCityID,
                    inSellerDTO.HasCvr,
                    inSellerDTO.CVR

                );
            }
            return seller;
        }
    }
}
