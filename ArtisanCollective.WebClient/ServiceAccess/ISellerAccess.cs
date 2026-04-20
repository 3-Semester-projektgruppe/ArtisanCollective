using ArtisanCollective.WebClient.Models;

namespace ArtisanCollective.WebClient.ServiceAccess
{
    public interface ISellerAccess
    {
        Task<IEnumerable<Seller>?>? GetSellersAsync(int id = -1);
    }
}
