using AkvelonSmallAPI.src.Application.Dtos;

namespace AkvelonSmallAPI.src.Application.Interfaces;

public interface IPostService
{
    Task<PostDto> CreatePostAsync(CreatePostDto dto);
    Task<IEnumerable<PostDto>> GetAllAsync();
    Task<PostDto?> GetByIdAsync(int id);
}
