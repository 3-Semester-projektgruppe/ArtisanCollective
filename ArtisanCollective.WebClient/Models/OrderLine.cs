using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ArtisanCollective.WebClient.Models;

public class OrderLine
{
    public OrderLine() {    }

    public OrderLine(int quantity, decimal pricePerItem, Jewelry jewelry)
    {
        this.Jewelry = jewelry;
        this.Quantity = quantity;
        this.PricePerItem = pricePerItem;
    }
    
    [DisplayName("Smykke")]
    public Jewelry Jewelry { get; set; }
    
    [DisplayName("Antal")]
    public int Quantity { get; set; }
    [DisplayName("Pris")]
    public decimal PricePerItem { get; set; }
}