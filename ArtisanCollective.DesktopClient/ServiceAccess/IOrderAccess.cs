using ArtisanCollective.DesktopClient.Model;

namespace ArtisanCollective.WebClient.ServiceAccess
{
    public interface IOrderAccess
    {
        Task<IEnumerable<Order>?>? GetOrdersAsync(int id = -1);
    }
}
