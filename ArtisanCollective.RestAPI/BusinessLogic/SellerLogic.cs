namespace ArtisanCollective.RestAPI.BusinessLogic
{
    public class SellerLogic : ISellerLogic
    {
        private readonly ISellerAccess _SellerAccess;
        public SellerLogic(ISellerAccess inSellerAccess) 
        { 
            _SellerAccess = inSellerAccess;
        }
        public int Add(SellerDTO SellerToAdd)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<SellerDTO?>? GetAllSellers()
        {
            throw new NotImplementedException();
        }

        public SellerDTO? GetSellerByID(int id)
        {
            throw new NotImplementedException();
        }

        private bool IsValidSeller(Seller sellerToCheck)
        {
            throw new NotImplementedException();
        }
    }
}
