using AkvelonSmallAPI.src.Application.Dtos;
using AkvelonSmallAPI.src.Application.Interfaces;
using AkvelonSmallAPI.src.Domain;

namespace AkvelonSmallAPI.src.Application.Services;

public class PersonService(IUnitOfWork uow) : IPersonService
{
    private readonly IUnitOfWork _uow = uow;

    public async Task<CreatedPersonDto> CreatePersonAsync(CreatePersonDto dto)
    {
        var person = new Person
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName
        };

        await _uow.Persons.AddAsync(person);
        await _uow.CommitAsync();

        return  new CreatedPersonDto
        {
            Id = person.Id,
            FirstName = person.FirstName,
            LastName = person.LastName
        };
    }

   
    public async Task AssignPostAsync(int personId, int postId)
    {            
        await _uow.PersonPosts.AddAsync(new PersonPost { PersonId = personId, PostId = postId });
        await _uow.CommitAsync();
    }

    public async Task<IEnumerable<PersonWithPostsDto>> GetAllWithPostsAsync()
    {
        var persons = await _uow.Persons.GetAllWithPostsAsync();
        return persons.Select(p => new PersonWithPostsDto
        {
            Id = p.Id,
            FirstName = p.FirstName,
            LastName = p.LastName,
            Posts = p.PersonPosts.Select(pp => new PostDto
            {
                Id = pp.Post.Id,
                Title = pp.Post.Title
            }).ToList()
        });
    }

    public async Task<PersonWithPostsDto?> GetByIdWithPostsAsync(int id)
    {
        var person = await _uow.Persons.GetByIdWithPostsAsync(id);
        if (person is null) return null;

        return new PersonWithPostsDto
        {
            Id = person.Id,
            FirstName = person.FirstName,
            LastName = person.LastName,
            Posts = person.PersonPosts.Select(pp => new PostDto
            {
                Id = pp.Post.Id,
                Title = pp.Post.Title
            }).ToList()
        };
    }
}
