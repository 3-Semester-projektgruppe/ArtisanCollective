namespace ArtisanCollective.WebClient.Models;

public class Order
{
    public List<OrderLine> Lines { get; set; } = new List<OrderLine>();
}