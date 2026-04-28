using ArtisanCollective.DataAccess.Model;
using ArtisanCollective.DataAccess.DatabaseAccess;
using ArtisanCollective.DataAccess.Model;
using ArtisanCollective.RestAPI.DTO;
using ArtisanCollective.RestAPI.ModelConvert;

namespace ArtisanCollective.RestAPI.BusinessLogic;

public class JewelryLogic : IJewelryLogic
{
    private readonly IJewelryAccess _jewelryAccess;

    public JewelryLogic(IJewelryAccess inJewelryAccess)
    {
        _jewelryAccess = inJewelryAccess;
    }

    public IEnumerable<JewelryDTO?>? GetAllJewelries()
    {
        IEnumerable<Jewelry>? allJewelries = _jewelryAccess.getAllJewelries();
        return JewelryDTOConvert.GetJewelryDTOCollection(allJewelries);
    }

    public JewelryDTO? GetJewelryById(int id)
    {
        Jewelry? jewelry = _jewelryAccess.GetJewelryById(id);
        return JewelryDTOConvert.GetJewelryDTO(jewelry);
    }
    
    public bool InsertJewelryToDataBase(Jewelry jewelry)
    {
        return _jewelryAccess.CreateJewelry(jewelry) > 0;
    }

    bool IJewelryLogic.UpdateJewelry(Jewelry jewelry)
    {
        throw new NotImplementedException();
    }

    public bool DeleteJewelryById(int jewelryId)
    {
        throw new NotImplementedException();
    }
}