namespace AkvelonSmallAPI.src.Domain;

public class PersonPost
{
    public int PersonId { get; set; }
    public Person Person { get; set; } = null!;

    public int PostId { get; set; }
    public Post Post { get; set; } = null!;
}
