using System;
using System.Collections.Generic;
using System.Text;

namespace ArtisanCollective.DataAccess.Model
{
    public class Order
    {
        public Order() { }


        public int? OrderId { get; set; }
        //public int? ProductNO { get; set; }
        //public int? CustomerNO { get; set; }
        public Customer Customer { get; set; }
        public decimal? Price { get { decimal totalPrice = 0; foreach (OrderLine ol in OrderLines) { totalPrice += ol.Price; } return totalPrice; } }
        public List<OrderLine?>? OrderLines { get; set; }
        public DateTime DateOfOrder { get; set; }
        //public OrderLine orderLine { get; set; }
    }
}