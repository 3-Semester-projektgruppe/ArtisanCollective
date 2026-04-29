using ArtisanCollective.RestAPI.DTO;
using ArtisanCollective.DataAccess;
using ArtisanCollective.DataAccess.Model;

namespace ArtisanCollective.RestAPI.ModelConvert
{
    public class SellerDTOConvert
    {

        public static List<SellerDTO?>? GetSellerDTOCollection(IEnumerable<Product> inSellers)
        {
            List<SellerDTO> sellerDTOList = new();
            foreach(Product inSeller in inSellers)
            {
                sellerDTOList.Add(ConvertSellerToDTO(inSeller));

            }
            return sellerDTOList;
        }


        /*
         * #TODO
         * Handle seller is Null
         * throw InvalidArgument exception??
         * 
         */

        public static SellerDTO? GetSellerDTO(Product inSeller)
        {
            SellerDTO newSellerDTO = null;
            if (inSeller != null)
            {
                 newSellerDTO = ConvertSellerToDTO(inSeller); 
            }
            return newSellerDTO;
        }
        private static SellerDTO ConvertSellerToDTO(Product inSeller) 
        {
            SellerDTO newSellerDTO = null;
            if (inSeller != null)
            {
                newSellerDTO = new();
                newSellerDTO.PersonType = inSeller.PersonType;
                newSellerDTO.ID = inSeller.ID;
                newSellerDTO.FirstName = inSeller.FirstName;
                newSellerDTO.LastName = inSeller.LastName;
                newSellerDTO.PhoneNo = inSeller.PhoneNO.PhoneNO;
                newSellerDTO.Email = inSeller.Email.Email;
                newSellerDTO.StreetName = inSeller.StreetName;
                newSellerDTO.PropertyNO = inSeller.PropertyNO;
                newSellerDTO.Zipcode = inSeller.ZipcodeCity.ZipCode;
                newSellerDTO.City = inSeller.ZipcodeCity.City;
                newSellerDTO.HasCVR = inSeller.HasCVR;
                if (inSeller.HasCVR)
                {
                    newSellerDTO.CVR = inSeller.CVR;
                }
                else
                {
                    newSellerDTO.CVR = "-1";
                }
            }
            return newSellerDTO;
        }



        //public static Product? GetSeller(SellerDTO inSellerDTO) // Tager En seller fra frontend laver det om til et objekt så det kan sendes til database
        //{
        //    Product seller = null;
        //    if (inSellerDTO != null)
        //    {
        //        seller = new Product(
        //            inSellerDTO.FirstName,
        //            inSellerDTO.LastName,
        //            inSellerDTO.PhoneNo,
        //            inSellerDTO.Email,
        //            inSellerDTO.StreetName,
        //            inSellerDTO.PropertyNo,
        //            inSellerDTO.ZipcodeCityID,
        //            inSellerDTO.HasCvr,
        //            inSellerDTO.CVR

        //        );
        //    }
        //    return seller;
        //}
    }
}
