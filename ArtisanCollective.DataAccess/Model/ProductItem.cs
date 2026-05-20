using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Text;

namespace ArtisanCollective.DataAccess.Model
{
    public class ProductItem
    {
        public ProductItem() { }
        public ProductItem(int productId, string productName, decimal price)
        {
            this.ProductID = productId;
            this.ProductName = productName;
            this.Price = price;
            

        }

        public int? ProductID { get; set; }
        public string? ProductName { get; set; }
        public decimal? Price { get; set; }
        

    }
}
