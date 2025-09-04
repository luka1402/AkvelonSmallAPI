namespace AkvelonSmallAPI.src.Domain;

public class Person
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public ICollection<PersonPost> PersonPosts { get; set; } = new List<PersonPost>();
}
