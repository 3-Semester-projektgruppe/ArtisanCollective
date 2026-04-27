namespace ArtisanCollective.DataAccess.Model;

public class JewelryPrice
{
    public JewelryPrice(decimal price, DateTime date)
    {
        this.Price = price;
        this.Date = date;
    }
    public decimal Price { get; set; }
    public DateTime Date { get; set; }
}