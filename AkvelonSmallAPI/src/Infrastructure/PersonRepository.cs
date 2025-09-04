using AkvelonSmallAPI.src.Application.Interfaces;
using AkvelonSmallAPI.src.Domain;
using Microsoft.EntityFrameworkCore;

namespace AkvelonSmallAPI.src.Infrastructure;

public class PersonRepository : GenericRepository<Person>, IPersonRepository
{
   

    public PersonRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Person>> GetAllWithPostsAsync()
    {
        return await _context.Persons
            .Include(p => p.PersonPosts)
                .ThenInclude(pp => pp.Post)
            .ToListAsync();
    }

    public async Task<Person?> GetByIdWithPostsAsync(int id)
    {
        return await _context.Persons
            .Include(p => p.PersonPosts)
                .ThenInclude(pp => pp.Post)
            .FirstOrDefaultAsync(p => p.Id == id);
    }
}
