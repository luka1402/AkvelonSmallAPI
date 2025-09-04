using AkvelonSmallAPI.src.Application.Dtos;
using AkvelonSmallAPI.src.Application.Interfaces;
using AkvelonSmallAPI.src.Application.Services;
using AkvelonSmallAPI.src.Domain;
using Moq;

namespace AkvelonSmallApi.Tests.UnitTest;

[TestFixture]
public class PostServiceTests
{
    private Mock<IUnitOfWork> _uowMock = null!;
    private Mock<IGenericRepository<Post>> _postRepoMock = null!;
    private IPostService _postService = null!;

    [SetUp]
    public void Setup()
    {
        _postRepoMock = new Mock<IGenericRepository<Post>>();
        _uowMock = new Mock<IUnitOfWork>();

        _uowMock.SetupGet(u => u.Posts).Returns(_postRepoMock.Object);

        _postService = new PostService(_uowMock.Object);
    }

    [Test]
    public async Task CreatePostAsync_ShouldReturnPostDto()
    {
        // Arrange
        var dto = new CreatePostDto { Title = "New Post" };
        Post? capturedPost = null;

        _postRepoMock.Setup(r => r.AddAsync(It.IsAny<Post>()))
                     .Callback<Post>(p => capturedPost = p)
                     .Returns(Task.CompletedTask);

        _uowMock.Setup(u => u.CommitAsync()).ReturnsAsync(1);

        // Act
        var result = await _postService.CreatePostAsync(dto);

        // Assert
        Assert.IsNotNull(result);
        Assert.That(result.Title, Is.EqualTo(dto.Title));
        Assert.That(capturedPost?.Title, Is.EqualTo(dto.Title));
        _postRepoMock.Verify(r => r.AddAsync(It.IsAny<Post>()), Times.Once);
        _uowMock.Verify(u => u.CommitAsync(), Times.Once);
    }

    [Test]
    public async Task GetAllAsync_ShouldReturnAllPosts()
    {
        // Arrange
        var posts = new List<Post>
        {
            new Post { Id = 1, Title = "Post 1" },
            new Post { Id = 2, Title = "Post 2" }
        };

        _postRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(posts);

        // Act
        var result = (await _postService.GetAllAsync()).ToList();

        // Assert
        Assert.That(result.Count, Is.EqualTo(2));
        Assert.That(result[0].Title, Is.EqualTo("Post 1"));
        Assert.That(result[1].Title, Is.EqualTo("Post 2"));
    }

    [Test]
    public async Task GetByIdAsync_ShouldReturnPostDto_WhenPostExists()
    {
        // Arrange
        var post = new Post { Id = 5, Title = "Found Post" };

        _postRepoMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(post);

        // Act
        var result = await _postService.GetByIdAsync(5);

        // Assert
        Assert.IsNotNull(result);
        Assert.That(result?.Id, Is.EqualTo(5));
        Assert.That(result?.Title, Is.EqualTo("Found Post"));
    }

    [Test]
    public async Task GetByIdAsync_ShouldReturnNull_WhenPostNotFound()
    {
        // Arrange
        _postRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Post?)null);

        // Act
        var result = await _postService.GetByIdAsync(99);

        // Assert
        Assert.IsNull(result);
    }
}
