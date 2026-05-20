namespace ArtisanCollective.DataAccess.Model;

public class Jewelry
{
    public Jewelry(int jewerlyId,string title, string description, string category, string material, string colour,string status ,string size, string jewelryQuantity)
    {
        this.JewerlyId = jewerlyId;
        this.Title = title;
        this.Description = description; 
        this.Category = category;
        this.Colour = colour;
        this.Size = size;
        this.JewelryQuantity = jewelryQuantity;
        this.Material  = material;
        
    }
    public int JewerlyId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Category { get; set; }
    public string Colour { get; set; }
    public string Size { get; set; }
    public string JewelryQuantity { get; set; }
    public string Material { get; set; }
    public decimal Price { get; set; }
    
    //public string ImageUrl { get; set; }
    
    public List<JewelryItem> ProductItems { get; set; }
    public List<Tag> Tags { get; set; }
    public List<JewelryPrice> Prices { get; set; }
}