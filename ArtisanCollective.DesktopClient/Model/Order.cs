using System;
using System.Collections.Generic;
using System.Text;

namespace ArtisanCollective.DesktopClient.Model
{
    public class Order
    {
        public Order() { }


        public int? OrderId { get; set; }
        public int? ProductNO { get; set; }
        public int? CustomerNO { get; set; }
        public decimal? Price { get; set; }
        public OrderLine orderLine { get; set; }
    }
}
}
