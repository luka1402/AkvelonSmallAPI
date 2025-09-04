using AkvelonSmallAPI.src.Application.Dtos;
using AkvelonSmallAPI.src.Application.Interfaces;
using AkvelonSmallAPI.src.Application.Services;
using AkvelonSmallAPI.src.Domain;
using Moq;

namespace AkvelonSmallApi.Tests.UnitTest;

[TestFixture]
public class PersonServiceTests
{
    private Mock<IUnitOfWork> _uowMock = null!;
    private Mock<IPersonRepository> _personRepoMock = null!;
    private Mock<IGenericRepository<PersonPost>> _personPostRepoMock = null!;
    private IPersonService _personService = null!;

    [SetUp]
    public void Setup()
    {
        _personRepoMock = new Mock<IPersonRepository>();
        _personPostRepoMock = new Mock<IGenericRepository<PersonPost>>();

        _uowMock = new Mock<IUnitOfWork>();
        _uowMock.SetupGet(u => u.Persons).Returns(_personRepoMock.Object);
        _uowMock.SetupGet(u => u.PersonPosts).Returns(_personPostRepoMock.Object);

        _personService = new PersonService(_uowMock.Object);
    }

    [Test]
    public async Task CreatePersonAsync_ShouldReturnCreatedPersonDto()
    {
        // Arrange
        var dto = new CreatePersonDto { FirstName = "John", LastName = "Doe" };
        Person? capturedPerson = null;
        _personRepoMock.Setup(r => r.AddAsync(It.IsAny<Person>()))
                       .Callback<Person>(p => capturedPerson = p)
                       .Returns(Task.CompletedTask);
        _uowMock.Setup(u => u.CommitAsync()).ReturnsAsync(1);

        // Act
        var result = await _personService.CreatePersonAsync(dto);

        // Assert
        Assert.IsNotNull(result);
        Assert.That(result.FirstName, Is.EqualTo(dto.FirstName));
        Assert.That(result.LastName, Is.EqualTo(dto.LastName));
        Assert.That(result.FirstName, Is.SameAs(capturedPerson?.FirstName));
    }

    [Test]
    public async Task AssignPostAsync_ShouldCallAddAsyncAndCommit()
    {
        // Arrange
        int personId = 1;
        int postId = 2;

        _personPostRepoMock.Setup(r => r.AddAsync(It.IsAny<PersonPost>()))
                           .Returns(Task.CompletedTask);
        _uowMock.Setup(u => u.CommitAsync()).ReturnsAsync(1);

        // Act
        await _personService.AssignPostAsync(personId, postId);

        // Assert
        _personPostRepoMock.Verify(r => r.AddAsync(
            It.Is<PersonPost>(pp => pp.PersonId == personId && pp.PostId == postId)), Times.Once);
        _uowMock.Verify(u => u.CommitAsync(), Times.Once);
    }

    [Test]
    public async Task GetAllWithPostsAsync_ShouldReturnPersonWithPostsDtoList()
    {
        // Arrange
        var persons = new List<Person>
        {
            new Person
            {
                Id = 1,
                FirstName = "Alice",
                LastName = "Smith",
                PersonPosts = new List<PersonPost>
                {
                    new PersonPost { Post = new Post { Id = 10, Title = "Post 1" } }
                }
            }
        };
        _personRepoMock.Setup(r => r.GetAllWithPostsAsync()).ReturnsAsync(persons);

        // Act
        var result = await _personService.GetAllWithPostsAsync();

        // Assert
        Assert.IsNotNull(result);
        var personDto = result.First();
        Assert.That(personDto.FirstName, Is.EqualTo("Alice"));
        Assert.That(personDto.Posts.Count, Is.EqualTo(1));
        Assert.That(personDto.Posts.First().Title, Is.EqualTo("Post 1"));
    }

    [Test]
    public async Task GetByIdWithPostsAsync_ShouldReturnPersonWithPostsDto()
    {
        // Arrange
        var person = new Person
        {
            Id = 1,
            FirstName = "Bob",
            LastName = "Brown",
            PersonPosts = new List<PersonPost>
            {
                new PersonPost { Post = new Post { Id = 20, Title = "Post A" } }
            }
        };
        _personRepoMock.Setup(r => r.GetByIdWithPostsAsync(1)).ReturnsAsync(person);

        // Act
        var result = await _personService.GetByIdWithPostsAsync(1);

        // Assert
        Assert.IsNotNull(result);
        Assert.That(result?.FirstName, Is.EqualTo("Bob"));
        Assert.That(result?.Posts.Count, Is.EqualTo(1));
        Assert.That(result?.Posts.First().Title, Is.EqualTo("Post A"));
    }

    [Test]
    public async Task GetByIdWithPostsAsync_ShouldReturnNull_WhenPersonNotFound()
    {
        // Arrange
        _personRepoMock.Setup(r => r.GetByIdWithPostsAsync(99)).ReturnsAsync((Person?)null);

        // Act
        var result = await _personService.GetByIdWithPostsAsync(99);

        // Assert
        Assert.IsNull(result);
    }
}
