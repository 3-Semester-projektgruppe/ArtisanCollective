using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ArtisanCollective.WebClient.Models;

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
        [Required]
        [DisplayName("Smykke")]
        public string? ProductName { get; set; }
        [Required]
        [DisplayName("Pris")]
        public decimal? Price {  get; set; }
        [Required]
        [DisplayName("Antal")]
        public int? Quantity { get; set; }

}
