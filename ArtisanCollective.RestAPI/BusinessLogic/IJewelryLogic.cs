using ArtisanCollective.DataAccess.Model;
using ArtisanCollective.RestAPI.DTO;

namespace ArtisanCollective.RestAPI.BusinessLogic;

public interface IJewelryLogic
{
    IEnumerable<JewelryDTO?>? GetAllJewelries();
    JewelryDTO? GetJewelryById(int id);
    bool InsertJewelryToDataBase(Jewelry jewelry);
    bool UpdateJewelry(Jewelry jewelry);
    bool DeleteJewelryById(int jewelryId);
    bool CheckStock(int jewelryId, int requestedQuantity);
    bool ReduceStock(int jewelryId, int requestedQuantity);
}