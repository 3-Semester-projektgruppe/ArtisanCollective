using ArtisanCollective.DesktopClient.Model;

namespace ArtisanCollective.WebClient.ServiceAccess
{
    public interface IOrderAccess
    {
        Task<IEnumerable<Order>?>? GetOrderyAsync(int id = -1);
    }
}
