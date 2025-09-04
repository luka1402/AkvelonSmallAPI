using AkvelonSmallAPI.src.Application.Dtos;
using AkvelonSmallAPI.src.Application.Interfaces;
using AkvelonSmallAPI.src.Domain;

namespace AkvelonSmallAPI.src.Application.Services;

public class PostService : IPostService
{
    private readonly IUnitOfWork _uow;

    public PostService(IUnitOfWork uow) => _uow = uow;

   
    public async Task<PostDto> CreatePostAsync(CreatePostDto dto)
    {
       
        var post = new Post
        {
            Title = dto.Title
        };

        await _uow.Posts.AddAsync(post);
        await _uow.CommitAsync();
        return new PostDto
        {
            Id = post.Id,
            Title = dto.Title
        };
        
    }

    public async Task<IEnumerable<PostDto>> GetAllAsync()
    {
        var posts = await _uow.Posts.GetAllAsync();
        return new List<PostDto>(posts.Select(p => new PostDto
        {
            Id = p.Id,
            Title = p.Title
        }));
    }

    public async Task<PostDto?> GetByIdAsync(int id)
    {
        var post =  await _uow.Posts.GetByIdAsync(id);
        return post is not null ? new PostDto
        {
            Id = post.Id,
            Title = post.Title
        } : null;   
    }
}
