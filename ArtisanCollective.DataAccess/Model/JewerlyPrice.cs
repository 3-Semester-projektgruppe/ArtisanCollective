namespace ArtisanCollective.DataAccess.Model;

public class JewerlyPrice
{
    public JewerlyPrice(decimal price, DateTime date)
    {
        this.Price = price;
        this.Date = date;
    }
    public decimal Price { get; set; }
    public DateTime Date { get; set; }
}