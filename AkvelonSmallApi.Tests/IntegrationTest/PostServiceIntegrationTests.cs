using AkvelonSmallAPI.src.Application.Dtos;
using AkvelonSmallAPI.src.Application.Interfaces;
using AkvelonSmallAPI.src.Application.Services;
using AkvelonSmallAPI.src.Domain;
using AkvelonSmallAPI.src.Infrastructure;
using NUnit.Framework;
using System.Linq;
using System.Threading.Tasks;

namespace AkvelonSmallApi.Tests.Integration;

[TestFixture]
public class PostServiceIntegrationTests
{
    private AppDbContext _context = null!;
    private IUnitOfWork _uow = null!;
    private IPostService _postService = null!;

    [SetUp]
    public void Setup()
    {
        _context = TestDbContextFactory.Create();
        _uow = new EfUnitOfWork(_context);
        _postService = new PostService(_uow);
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
    public async Task CreatePostAsync_ShouldCreatePost()
    {
        var dto = new CreatePostDto { Title = "New Post" };
        var result = await _postService.CreatePostAsync(dto);

        Assert.IsNotNull(result);
        Assert.That(result.Title, Is.EqualTo(dto.Title));
        Assert.Greater(result.Id, 0);
    }

    [Test]
    public async Task GetAllAsync_ShouldReturnAllPosts()
    {
        var post1 = await _postService.CreatePostAsync(new CreatePostDto { Title = "Post 1" });
        var post2 = await _postService.CreatePostAsync(new CreatePostDto { Title = "Post 2" });

        var allPosts = await _postService.GetAllAsync();

        Assert.IsNotNull(allPosts);
        Assert.IsTrue(allPosts.Any(p => p.Id == post1.Id));
        Assert.IsTrue(allPosts.Any(p => p.Id == post2.Id));
    }

    [Test]
    public async Task GetByIdAsync_ShouldReturnPost_WhenExists()
    {
        var post = await _postService.CreatePostAsync(new CreatePostDto { Title = "Post XYZ" });

        var result = await _postService.GetByIdAsync(post.Id);

        Assert.IsNotNull(result);
        Assert.That(result?.Id, Is.EqualTo(post.Id));
        Assert.That(result?.Title, Is.EqualTo(post.Title));
    }

    [Test]
    public async Task GetByIdAsync_ShouldReturnNull_WhenPostDoesNotExist()
    {
        var result = await _postService.GetByIdAsync(9999);
        Assert.IsNull(result);
    }
}




