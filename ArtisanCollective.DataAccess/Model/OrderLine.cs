namespace ArtisanCollective.DataAccess.Model;

public class OrderLine
{
    public OrderLine() {    }

    

    //public OrderLine(Product product, int quantity, decimal pricePerItem)
    //{
    //    this.Product = product;
    //    this.Quantity = quantity;
    //    this.PricePerItem = pricePerItem;
    //}
    public ProductItem Product { get; set; }
    //public int ProductNO { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get { return (decimal)Product.Price * Quantity; } }
    //public decimal PricePerItem { get; set; }
    
}