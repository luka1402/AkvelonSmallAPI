using AkvelonSmallAPI.src.Domain;

namespace AkvelonSmallAPI.src.Application.Interfaces;

public interface IPersonRepository : IGenericRepository<Person>
{
    Task<Person?> GetByIdWithPostsAsync(int id);
    Task<IEnumerable<Person>> GetAllWithPostsAsync();   
    
}
