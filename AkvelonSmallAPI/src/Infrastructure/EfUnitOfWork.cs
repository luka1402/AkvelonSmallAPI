using AkvelonSmallAPI.src.Application.Interfaces;
using AkvelonSmallAPI.src.Domain;
using Microsoft.EntityFrameworkCore.Storage;

namespace AkvelonSmallAPI.src.Infrastructure;

public class EfUnitOfWork : IUnitOfWork, IDisposable
{
    private readonly AppDbContext _context;
    private IDbContextTransaction? _transaction;

    public EfUnitOfWork(AppDbContext context)
    {
        _context = context;

       
        Persons = new PersonRepository(_context);
        Posts = new GenericRepository<Post>(_context);
        PersonPosts = new GenericRepository<PersonPost>(_context);
    }

    public IPersonRepository Persons { get; }
    public IGenericRepository<Post> Posts { get; }
    public IGenericRepository<PersonPost> PersonPosts { get; }

    
    public async Task<int> CommitAsync()
    {
        if (_transaction == null)
            _transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var result = await _context.SaveChangesAsync();
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
            return result;
        }
        catch
        {
            await RollbackAsync();
            throw;
        }
    }

    
    public async Task RollbackAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}


