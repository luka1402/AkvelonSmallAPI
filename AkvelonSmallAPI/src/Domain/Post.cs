namespace AkvelonSmallAPI.src.Domain;

public class Post
{
    public int Id { get; set; } 
    public string Title { get; set; } = string.Empty;

    public ICollection<PersonPost> PersonPosts { get; set; } = new List<PersonPost>();
}
