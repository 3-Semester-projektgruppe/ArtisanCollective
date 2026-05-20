using System;
using System.Collections.Generic;
using System.Text;

namespace ArtisanCollective.DesktopClient.Model
{
    public class OrderLine
    {
        public OrderLine()
        {
            
        }
        public Product Product { get; set; }
        public int Quantity { get; set; }
        //public decimal PricePerItem { get; set; }
        public decimal Price { get { return (decimal)Product.Price * Quantity; } } //TODO skal nok ændres senere
    }
}
