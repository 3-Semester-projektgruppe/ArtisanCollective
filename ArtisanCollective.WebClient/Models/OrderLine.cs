using System.ComponentModel;
namespace ArtisanCollective.WebClient.Models;

public class OrderLine
{
    public OrderLine() { }

    public OrderLine(int quantity, decimal pricePerItem, Product product)
    {
        this.Product = product;
        this.Quantity = quantity;
        this.PricePerItem = pricePerItem;
    }

    [DisplayName("Produkt")]
    public Product Product { get; set; }

    [DisplayName("Antal")]
    public int Quantity { get; set; }

    [DisplayName("Pris")]
    public decimal PricePerItem { get; set; }
}