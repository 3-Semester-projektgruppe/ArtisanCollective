
using ArtisanCollective.WebClient.Models;

namespace ArtisanCollective.WebClient.BusinessLogic;

public interface ICartLogic
{
    Order GetCart();
    Task AddToCart(Product product);
    void RemoveFromCart(int productId);
    Task UpdateQuantity(int productId, int quantity);
    void ClearCart();
}