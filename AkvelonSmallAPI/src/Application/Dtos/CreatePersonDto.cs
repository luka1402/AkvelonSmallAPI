using AkvelonSmallAPI.src.Domain;

namespace AkvelonSmallAPI.src.Application.Dtos;

public class CreatePersonDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;        
}
