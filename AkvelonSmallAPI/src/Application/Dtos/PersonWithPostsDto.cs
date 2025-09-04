using AkvelonSmallAPI.src.Domain;

namespace AkvelonSmallAPI.src.Application.Dtos;

public class PersonWithPostsDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public List<PostDto> Posts { get; set; } = new();
}
