using System;


namespace ArtisanCollective.DesktopClient.Model
{
    public class Order
    {
        public Order() { }


        public int? OrderId { get; set; }
        public Customer Customer { get; set; }
        // public decimal? Price { get; set; }
        public decimal? Price { get { decimal totalPrice = 0; foreach (OrderLine ol in OrderLines) { totalPrice += ol.Price; } return totalPrice; } } // TODO Skal nok ændres senere
        public List<OrderLine?>? OrderLines { get; set; }
        public DateTime DateOfOrder { get; set; }

        public override string? ToString()
        {
            return $"Order id: {OrderId}, Kunde id: {Customer.CustomerID}, ordre dato: {DateOfOrder}";
        }
    }
}

