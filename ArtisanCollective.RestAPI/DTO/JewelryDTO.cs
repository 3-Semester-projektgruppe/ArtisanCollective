namespace ArtisanCollective.RestAPI.DTO;

public class JewelryDTO
{
    public int JewelryId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Category { get; set; }
    public string Material { get; set; }
    public string Colour { get; set; }
    public string Size { get; set; }
    public string JewelryQuantity { get; set; }
    
    //public string ImageUrl { get; set; }
    
    public decimal Price { get; set; }
    
    
}