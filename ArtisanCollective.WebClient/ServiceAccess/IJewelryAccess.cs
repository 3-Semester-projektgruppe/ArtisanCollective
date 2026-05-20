using ArtisanCollective.WebClient.Models;

namespace ArtisanCollective.WebClient.ServiceAccess
{
    public interface IJewelryAccess
    {
        Task<IEnumerable<Jewelry>?>? GetJewelryAsync(int id = -1);
        Task<bool>? CheckStockAsync(int jewelryId, int quantity);
        Task<bool>? ReduceStockAsync(int jewelryId, int quantity);
    }
}