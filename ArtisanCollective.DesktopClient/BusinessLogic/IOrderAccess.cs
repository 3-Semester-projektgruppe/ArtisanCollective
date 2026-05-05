using ArtisanCollective.DesktopClient.Model;

namespace ArtisanCollective.DesktopClient.BusinessLogic
{
    internal interface IOrderAccess
    {
        Task<IEnumerable<Order>?> GetOrdersAsync();
    }
}