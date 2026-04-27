namespace ArtisanCollective.DataAccess.Model;

public class JewerlyItem
{
    public JewerlyItem(int productNo, Jewelry jewelry )
    {
        this.ProductNo = productNo;
        this.Jewelry = jewelry;
    }
    public int ProductNo { get; set; }
    public Jewelry Jewelry{ get; set; }
}