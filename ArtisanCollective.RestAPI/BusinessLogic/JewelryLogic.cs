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
    public bool CheckStock(int jewelryId, int requestedQuantity)
    {
        Jewelry? jewelry = _jewelryAccess.GetJewelryById(jewelryId);
        if (jewelry == null) return false;
    
        int stock = int.TryParse(jewelry.JewelryQuantity, out int qty) ? qty : 0;
        return requestedQuantity <= stock;
    }
    public bool ReduceStock(int jewelryId, int quantity)
    {
        return _jewelryAccess.ReduceStock(jewelryId, quantity);
    }
}