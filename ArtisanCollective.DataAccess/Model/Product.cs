using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Text;

namespace ArtisanCollective.DataAccess.Model
{
    public class Product
    {
        public Product() { }
        public Product(int productId, string productName, decimal price, int quantity)
        {
            this.ProductID = productId;
            this.ProductName = productName;
            this.Price = price;
            this.Quantity = quantity;
           
        }
        
        public int? ProductID { get; set; }
        public string? ProductName { get; set; }
        public decimal? Price {  get; set; }
        public int? Quantity { get; set; }

    }
}
