using AkvelonSmallAPI.src.Application.Dtos;

namespace AkvelonSmallAPI.src.Application.Interfaces;

public interface IPersonService
{
    Task<CreatedPersonDto> CreatePersonAsync(CreatePersonDto dto);
    Task AssignPostAsync(int personId, int postId);
    Task<IEnumerable<PersonWithPostsDto>> GetAllWithPostsAsync();
    Task<PersonWithPostsDto?> GetByIdWithPostsAsync(int id);
}
