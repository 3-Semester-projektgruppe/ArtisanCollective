namespace ArtisanCollective.DataAccess.Model;

public class Jewerly
{
    public Jewerly(int jewerlyId,string title, string description, string category, string material, string colour, string size, string jewelryQuantity)
    {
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
    
    public List<JewerlyItem> ProductItems { get; set; }
    public List<Tag> Tags { get; set; }
    public List<JewerlyPrice> Prices { get; set; }
}