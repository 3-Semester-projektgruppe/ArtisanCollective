using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ArtisanCollective.WebClient.Models;

public class OrderLine
{
    public OrderLine() {    }

    public OrderLine(int quantity, decimal pricePerItem, Jewerly jewerly)
    {
        this.Jewerly = jewerly;
        this.Quantity = quantity;
        this.PricePerItem = pricePerItem;
    }
    
    [DisplayName("Jewerly")]
    public Jewerly Jewerly { get; set; }
    
    [DisplayName("Quantity")]
    public int Quantity { get; set; }
    [DisplayName("Price")]
    public decimal PricePerItem { get; set; }
}