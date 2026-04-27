namespace ArtisanCollective.DataAccess.Model;

public class OrderLine
{
    public OrderLine() {    }

    public OrderLine(Jewerly jewerly, int quantity, decimal pricePerItem)
    {
        this.Jewerly = jewerly;
        this.Quantity = quantity;
        this.PricePerItem = pricePerItem;
    }
    public Jewerly Jewerly { get; set; }
    public int Quantity { get; set; }
    public decimal PricePerItem { get; set; }
    
}