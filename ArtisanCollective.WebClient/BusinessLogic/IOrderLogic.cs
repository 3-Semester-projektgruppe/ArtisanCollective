using ArtisanCollective.WebClient.Models;

namespace ArtisanCollective.WebClient.BusinessLogic;

public interface IOrderLogic
{
    Task<bool> SaveOrderAsync(Order cart, int customerId = 1);
}