namespace ArtisanCollective.DataAccess.Model;

public class Tag
{
    public Tag(int tagId,String tags)
    {
        this.TagId = tagId;
        this.Tags = tags;
    }
    public int TagId { get; set; }

    public string Tags { get; set; }
}