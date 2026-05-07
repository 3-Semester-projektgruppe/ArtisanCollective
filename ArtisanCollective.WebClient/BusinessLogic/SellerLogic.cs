using ArtisanCollective.WebClient.Models;
using ArtisanCollective.WebClient.ServiceAccess;

namespace ArtisanCollective.WebClient.BusinessLogic
{
    public class SellerLogic : ISellerLogic
    {
        readonly ISellerAccess _sellerAccess;
        public SellerLogic(IConfiguration inConfiguration)
        {
            _sellerAccess = new SellerServiceAccess(inConfiguration);
        }

        public async Task<IEnumerable<Seller>?> GetSellersAsync()
        {
            IEnumerable<Seller>? foundSellers = null;
            if (_sellerAccess != null)
            {
                foundSellers = await _sellerAccess.GetSellersAsync();
            }
            return foundSellers;
        }

        public async Task<Seller?> GetSellerByIdAsync(int sellerId)
        {
            Seller? foundSeller = null;
            if (_sellerAccess != null)
            {
                IEnumerable<Seller>? foundSellers = await _sellerAccess.GetSellersAsync(sellerId);
                if (foundSellers is not null)
                {
                    foundSeller = foundSellers.FirstOrDefault();
                }
            }
            return foundSeller;
        }
        /*

        public async Task<Seller?> CreateSellerAsync(Seller? seller)
        {
            bool wasOk = false;
            
            if (seller != null) { 
                wasOk = await _sellerAccess.CreateSellerAsync(seller);
             }

           return wasOk;


            
            
            
        }
        */
    }
}
