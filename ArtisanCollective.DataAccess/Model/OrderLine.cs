namespace ArtisanCollective.DataAccess.Model;

public class OrderLine
{
    public OrderLine() {    }

    public OrderLine(Jewelry jewelry, int quantity, decimal pricePerItem)
    {
        this.Jewelry = jewelry;
        this.Quantity = quantity;
        this.PricePerItem = pricePerItem;
    }
    public Jewelry Jewelry { get; set; }
    public int Quantity { get; set; }
    public decimal PricePerItem { get; set; }
    
}