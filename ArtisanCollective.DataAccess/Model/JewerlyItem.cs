namespace ArtisanCollective.DataAccess.Model;

public class JewerlyItem
{
    public JewerlyItem(int productNo, Jewerly jewerly )
    {
        this.ProductNo = productNo;
        this.Jewerly = jewerly;
    }
    public int ProductNo { get; set; }
    public Jewerly Jewerly{ get; set; }
}