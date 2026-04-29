using ArtisanCollective.WebClient.Models;
using ArtisanCollective.WebClient.ServiceAccess;

namespace ArtisanCollective.WebClient.BusinessLogic
{
    public class SellerLogic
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

        public async Task<Seller?> CreateSellerAsync(Seller? seller)
        {

            if (seller != null) { 
                bool succes = await _sellerAccess.CreateSellerAsync(seller);
             }

            return null;
           
            /*
             * Magi
             * Product -> API
             * API Siger JATAK
             * Return Task med Product eller status kode???
             */
        }
    }
}
