using ArtisanCollective.DataAccess.Model;

namespace ArtisanCollective.DataAccess.DatabaseAccess;

public interface IJewelryAccess
{
    IEnumerable<Jewelry>? getAllJewelries();
    Jewelry? GetJewelryById(int jewelryId);
    int CreateJewelry(Jewelry jewelryToAdd);
    bool UpdateJewelry(Jewelry jewelryToUpdate);
    bool DeleteJewelryById(int jewelryId);
    bool ReduceStock(int jewelryId, int quantity);
}