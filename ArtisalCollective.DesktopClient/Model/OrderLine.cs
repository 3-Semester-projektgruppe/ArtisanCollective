using System;
using System.Collections.Generic;
using System.Text;

namespace ArtisalCollective.DesktopClient.Model
{
    public class OrderLine
    {
        public OrderLine(Product product, int quantity, decimal pricePerItem)
        {
            this.Product = product;
            this.Quantity = quantity;
            this.PricePerItem = pricePerItem;
        }
        public Product Product { get; set; }
        public int Quantity { get; set; }
        public decimal PricePerItem { get; set; }
    }
}
