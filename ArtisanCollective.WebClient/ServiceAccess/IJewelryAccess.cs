using ArtisanCollective.WebClient.Models;

namespace ArtisanCollective.WebClient.ServiceAccess
{
    public interface IJewelryAccess
    {
        Task<IEnumerable<Jewelry>?>? GetJewelryAsync(int id = -1);
    }
}