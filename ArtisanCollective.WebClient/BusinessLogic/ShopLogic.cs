
using ArtisanCollective.WebClient.Models;
using ArtisanCollective.WebClient.ServiceAccess;

namespace ArtisanCollective.WebClient.BusinessLogic
{
    public class ShopLogic
    {
        private readonly IJewelryAccess _jewelryAccess;

        public ShopLogic(IJewelryAccess jewelryAccess)
        {
            _jewelryAccess = jewelryAccess;
        }

        public async Task<IEnumerable<Jewelry>?> GetAllJewelriesAsync()
        {
            return await _jewelryAccess.GetJewelryAsync() ?? Enumerable.Empty<Jewelry>();
        }

        public async Task<Jewelry?> GetJewelryByIdAsync(int id)
        {
            IEnumerable<Jewelry>? result = await _jewelryAccess.GetJewelryAsync(id);
            return result?.FirstOrDefault();
        }
    }
}
