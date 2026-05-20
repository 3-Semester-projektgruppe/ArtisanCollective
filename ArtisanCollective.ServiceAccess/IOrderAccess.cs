using ArtisanCollective.WebClient.Models;

namespace ArtisanCollective.WebClient.ServiceAccess
{
    public interface IOrderAccess
    {
        Task<bool> CreateOrderAsync(Order order);
    }
}
