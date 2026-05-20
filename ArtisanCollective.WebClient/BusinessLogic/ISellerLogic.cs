using ArtisanCollective.WebClient.Models;

namespace ArtisanCollective.WebClient.BusinessLogic;

public interface ISellerLogic
{
    Task<IEnumerable<Seller>?> GetSellersAsync();
    Task<Seller?> GetSellerByIdAsync(int sellerId);
}