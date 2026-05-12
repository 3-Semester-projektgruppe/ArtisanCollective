
namespace ArtisanCollective.WebClient.Models
{
    public class Order
    {
        public int? OrderId { get; set; }
        public int? CustomerNO { get; set; }
        public Customer? Customer { get; set; }
        public List<OrderLine> OrderLines { get; set; } = new List<OrderLine>();
    }

}
/*
namespace ArtisanCollective.WebClient.Models;

public class Order
{
    public List<OrderLine> Lines { get; set; } = new List<OrderLine>();
}

*/