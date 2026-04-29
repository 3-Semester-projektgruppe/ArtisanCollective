using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Text;

namespace ArtisanCollective.DataAccess.Model
{
    public class Product
    {
        public Product() { }


        public int? ProductID { get; set; }
        public string? ProductName { get; set; }
        public double? Price {  get; set; }
        public int? Quantity { get; set; }

    }
}
