using ArtisanCollective.DataAccess.Model;
using ArtisanCollective.RestAPI.DTO;

namespace ArtisanCollective.RestAPI.ModelConvert;

public class JewelryDTOConvert
{
    
    public static List<JewelryDTO> GetJewelryDTOCollection(IEnumerable<Jewelry> inJewelries)
    {
        List<JewelryDTO> jewelryDTOList = new();
        foreach (Jewelry inJewelry in inJewelries )
        {
            jewelryDTOList.Add(ConvertJewelryToDTO(inJewelry));
        }
        return jewelryDTOList;    
        
    }

    public static JewelryDTO? GetJewelryDTO(Jewelry inJewelry)
    {
        JewelryDTO? newJewelryDTO = null;
        if (inJewelry != null)
        {
            newJewelryDTO = ConvertJewelryToDTO(inJewelry);
        }
        return newJewelryDTO;
    }
    private static JewelryDTO ConvertJewelryToDTO(Jewelry inJewelry)
    {
        JewelryDTO newJewelryDTO = new();
        newJewelryDTO.JewelryId = inJewelry.JewerlyId;
        newJewelryDTO.Title = inJewelry.Title;
        newJewelryDTO.Description = inJewelry.Description;
        newJewelryDTO.Category = inJewelry.Category;
        newJewelryDTO.Material = inJewelry.Material;
        newJewelryDTO.Colour = inJewelry.Colour;
        newJewelryDTO.Size = inJewelry.Size;
        newJewelryDTO.JewelryQuantity = inJewelry.JewelryQuantity;
        newJewelryDTO.Price = inJewelry.Price;
        //newJewelryDTO.ImageUrl = inJewelry.ImageUrl;
        return newJewelryDTO;
    }
}