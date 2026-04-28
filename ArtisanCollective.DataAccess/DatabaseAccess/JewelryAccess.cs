using ArtisanCollective.DataAccess.Model;

namespace ArtisanCollective.DataAccess.DatabaseAccess;

public class JewelryAccess : IJewelryAccess
{
    public IEnumerable<Jewelry>? getAllJewelries()
    {
        throw new NotImplementedException();
    }

    public Jewelry? GetJewelryById(int jewelryId)
    {
        throw new NotImplementedException();
    }

    public int CreateJewelry(Jewelry jewelryToAdd)
    {
        throw new NotImplementedException();
    }

    public bool UpdateJewelry(Jewelry jewelryToUpdate)
    {
        throw new NotImplementedException();
    }

    public bool DeleteJewelryById(int jewelryId)
    {
        throw new NotImplementedException();
    }
}