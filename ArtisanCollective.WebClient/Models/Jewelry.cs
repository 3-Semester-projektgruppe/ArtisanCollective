using System.ComponentModel;

namespace ArtisanCollective.WebClient.Models;

public class Jewelry
{
    public Jewelry() { }

    public int JewelryId { get; set; }

    [DisplayName("Titel")]
    public string Title { get; set; }

    [DisplayName("Antal")]
    public string JewelryQuantity { get; set; }

    [DisplayName("Pris")]
    public decimal Price { get; set; }
    
    //public string ImageUrl { get; set; }
    public string Category { get; set; }
    public Seller Seller { get; set; }
    
}