using AkvelonSmallAPI.src.Application.Dtos;
using AkvelonSmallAPI.src.Application.Interfaces;
using AkvelonSmallAPI.src.Application.Services;
using AkvelonSmallAPI.src.Domain;
using AkvelonSmallAPI.src.Infrastructure;
using NUnit.Framework;
using System.Threading.Tasks;

namespace AkvelonSmallApi.Tests.Integration;

[TestFixture]
public class PersonServiceIntegrationTests
{
    private AppDbContext _context = null!;
    private IUnitOfWork _uow = null!;
    private IPersonService _personService = null!;

    [SetUp]
    public void Setup()
    {       
        _context = TestDbContextFactory.Create();
        _uow = new EfUnitOfWork(_context);
        _personService = new PersonService(_uow);
    }

    [TearDown]
    public void TearDown()
    {
        _uow.Dispose();
        _context.Dispose();
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {        
        var context = TestDbContextFactory.Create();
        context.Database.EnsureDeleted();
        context.Dispose();
    }

    [Test]
    public async Task CreatePersonAsync_ShouldCreatePerson()
    {
        var dto = new CreatePersonDto { FirstName = "Alice", LastName = "Smith" };
        var result = await _personService.CreatePersonAsync(dto);

        Assert.IsNotNull(result);
        Assert.That(result.FirstName, Is.EqualTo(dto.FirstName));
        Assert.That(result.LastName, Is.EqualTo(dto.LastName));
    }

    [Test]
    public async Task AssignPostAsync_ShouldLinkPostToPerson()
    {
        var personDto = await _personService.CreatePersonAsync(new CreatePersonDto { FirstName = "Bob", LastName = "Brown" });
        var post = new Post { Title = "Test Post" };
        await _uow.Posts.AddAsync(post);
        await _uow.CommitAsync();

        await _personService.AssignPostAsync(personDto.Id, post.Id);

        var personWithPosts = await _personService.GetByIdWithPostsAsync(personDto.Id);
        Assert.IsNotNull(personWithPosts);
        Assert.That(personWithPosts?.Posts.Count, Is.EqualTo(1));
        Assert.That(personWithPosts?.Posts[0].Title, Is.EqualTo(post.Title));
    }

    [Test]
    public async Task GetAllWithPostsAsync_ShouldReturnPersonsWithPosts()
    {
        var personDto = await _personService.CreatePersonAsync(new CreatePersonDto { FirstName = "Charlie", LastName = "Day" });
        var post = new Post { Title = "Post 123" };
        await _uow.Posts.AddAsync(post);
        await _uow.CommitAsync();
        await _personService.AssignPostAsync(personDto.Id, post.Id);

        var allPersons = await _personService.GetAllWithPostsAsync();

        Assert.IsNotNull(allPersons);
        Assert.IsTrue(allPersons.Any(p => p.Id == personDto.Id && p.Posts.Any(pp => pp.Title == post.Title)));
    }

    [Test]
    public async Task GetByIdWithPostsAsync_ShouldReturnPersonWithPosts()
    {
        var personDto = await _personService.CreatePersonAsync(new CreatePersonDto { FirstName = "Diana", LastName = "Prince" });
        var post = new Post { Title = "Post XYZ" };
        await _uow.Posts.AddAsync(post);
        await _uow.CommitAsync();
        await _personService.AssignPostAsync(personDto.Id, post.Id);

        var personWithPosts = await _personService.GetByIdWithPostsAsync(personDto.Id);

        Assert.IsNotNull(personWithPosts);
        Assert.That(personWithPosts?.FirstName, Is.EqualTo(personDto.FirstName));
        Assert.That(personWithPosts?.Posts.Count, Is.EqualTo(1));
        Assert.That(personWithPosts?.Posts[0].Title, Is.EqualTo(post.Title));
    }

    [Test]
    public async Task GetByIdWithPostsAsync_ShouldReturnNull_WhenPersonNotFound()
    {
        var result = await _personService.GetByIdWithPostsAsync(9999);
        Assert.IsNull(result);
    }
}

