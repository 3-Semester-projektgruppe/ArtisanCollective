
namespace ArtisanCollective.WebClient.Models
{
    public class Order
    {
        public Order() { }

        public Order(int? orderId, int? productNO, int? customerNO, decimal? price)
        {
            OrderId = orderId;
            ProductNO = productNO;
            CustomerNO = customerNO;
            Price = price;
        }

        public int? OrderId { get; set; }
        public int? ProductNO { get; set; }
        public int? CustomerNO { get; set; }
        public decimal? Price { get; set; } 
        public List<OrderLine> Lines { get; set; } = new List<OrderLine>();
    }
}
/*
namespace ArtisanCollective.WebClient.Models;

public class Order
{
    public List<OrderLine> Lines { get; set; } = new List<OrderLine>();
}

*/