using AkvelonSmallAPI.src.Domain;

namespace AkvelonSmallAPI.src.Application.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IPersonRepository Persons { get; }       
    IGenericRepository<Post> Posts { get; }
    IGenericRepository<PersonPost> PersonPosts { get; }

    Task<int> CommitAsync();   
    Task RollbackAsync();
}
