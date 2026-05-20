namespace ArtisanCollective.DataAccess.Model;

public class OrderLine
{
    public OrderLine() { }

    public ProductItem Product { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get { return (decimal)Product.Price * Quantity; } }
    
}