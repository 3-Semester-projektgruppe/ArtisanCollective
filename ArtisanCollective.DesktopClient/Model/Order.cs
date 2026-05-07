using System;


namespace ArtisanCollective.DesktopClient.Model
{
    public class Order
    {
        public Order() { }


        public int? OrderId { get; set; }
        public Customer Customer { get; set; }
        public decimal? Price { get; set; }
        public List<OrderLine?>? OrderLines { get; set; }
        public DateTime DateOfOrder { get; set; }
    }
}

