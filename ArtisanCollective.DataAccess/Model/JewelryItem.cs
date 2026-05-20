namespace ArtisanCollective.DataAccess.Model;

public class JewelryItem
{
    public JewelryItem(int productNo, Jewelry jewelry, JewelryItemStatus status)
    {
        this.ProductNo = productNo;
        this.Jewelry = jewelry;
        this.Status = status;
    }

    public int ProductNo { get; set; }
    public Jewelry Jewelry { get; set; }
    public JewelryItemStatus Status { get; set; }
    
}    
