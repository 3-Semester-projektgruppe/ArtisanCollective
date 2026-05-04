namespace ArtisanCollective.RestAPI.DTO
{
    public class ProductDTO
    {
        public ProductDTO() { }

        public ProductDTO(string productName, decimal price, int quantity)
        {
            this.ProductName = productName;
            this.Price = price;
            this.Quantity = quantity;

        }
        public ProductDTO(int productId, string productName, decimal price, int quantity)
            {
                this.ProductID = productId;
                this.ProductName = productName;
                this.Price = price;
                this.Quantity = quantity;

            }

            public int? ProductID { get; set; }
            public string? ProductName { get; set; }
            public decimal? Price { get; set; }
            public int? Quantity { get; set; }

        }
    
}
