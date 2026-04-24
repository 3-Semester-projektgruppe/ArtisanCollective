namespace ArtisanCollective.DataAccess.Model;

public class Tag
{
    public Tag(String tags)
    {
        this.Tags = tags;
    }

    public string Tags { get; set; }
}