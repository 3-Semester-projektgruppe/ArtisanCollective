using System.ComponentModel;

namespace ArtisanCollective.WebClient.Models;

public class Jewelry
{
    public Jewelry(int jewelryId,string title, string jewelryQuantity /*decimal price*/, Seller seller)
    {
        this.JewelryId = jewelryId;
        this.Title = title;
        this.JewelryQuantity = jewelryQuantity;
       // this.Price = price;
        this.Seller = seller;
    }
    public int JewelryId { get; set; }
    [DisplayName("Title")]
   public string Title { get; set; }
    [DisplayName("Antal")]
   public string JewelryQuantity { get; set; }
    [DisplayName("Pris")]
 //  public decimal Price { get; set; }
   //[DisplayName("Seller")]
   public Seller Seller { get; set; }
}
    