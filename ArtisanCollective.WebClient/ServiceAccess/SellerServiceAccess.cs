namespace ArtisanCollective.WebClient.ServiceAccess
{
    public class SellerServiceAccess : ServiceConnection, ISellerAccess
    {
        public GamerServiceAccess(IConfiguration inConfiguration) :
            base(inConfiguration["serviceUrlToUse"])
        {

        }
       
    }
}
