using AkvelonSmallAPI.src.Application.Dtos;
using AkvelonSmallAPI.src.Application.Interfaces;
using AkvelonSmallAPI.src.Application.Services;
using AkvelonSmallAPI.src.Application.Validators;
using AkvelonSmallAPI.src.Infrastructure;
using AkvelonSmallAPI.src.Infrastructure.Grpc.Server;
using FluentValidation;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddGrpc();


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddScoped<IUnitOfWork, EfUnitOfWork>();
builder.Services.AddScoped<IPersonService, PersonService>();
builder.Services.AddScoped<IPostService, PostService>();


builder.Services.AddScoped<IValidator<CreatePersonDto>, CreatePersonDtoValidator>();
builder.Services.AddScoped<IValidator<CreatePostDto>,  PostValidator>();
builder.Services.AddScoped<IValidator<AssignPostDto>, AssignPostDtoValidator>();


builder.WebHost.ConfigureKestrel(options =>
{
    // REST + Swagger → HTTP/1.1 + HTTPS
    options.ListenLocalhost(5297, o => o.Protocols = HttpProtocols.Http1);
    options.ListenLocalhost(7046, o => o.Protocols = HttpProtocols.Http1);

    // gRPC → HTTP/2 + HTTPS
    options.ListenLocalhost(5001, o =>
    {
        o.Protocols = HttpProtocols.Http2;
        o.UseHttps();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); 
}



app.MapPost("/persons", async (
    CreatePersonDto dto,
    IPersonService personService,
    IValidator<CreatePersonDto> validator) =>
{
    var validationResult = await validator.ValidateAsync(dto);
    if (!validationResult.IsValid)
        return Results.BadRequest(validationResult.Errors);

    try
    {
        var createdPerson = await personService.CreatePersonAsync(dto);
        return Results.Created($"/persons/{createdPerson.Id}", createdPerson);
    }
    catch (Exception ex)
    {
        return Results.BadRequest(ex.Message);
    }
});

app.MapGrpcService<UserGrpcService>();
app.MapGet("/persons", async (IPersonService personService) =>
{
    var persons = await personService.GetAllWithPostsAsync();
    return Results.Ok(persons);
});

app.MapGet("/persons/{id}", async (int id, IPersonService personService) =>
{
    var person = await personService.GetByIdWithPostsAsync(id);
    return person is not null ? Results.Ok(person) : Results.NotFound();
});

app.MapPost("/posts", async (
    CreatePostDto dto,
    IPostService postService,
    IValidator<CreatePostDto> validator) =>
{
    var validationResult = await validator.ValidateAsync(dto);
    if (!validationResult.IsValid)
        return Results.BadRequest(validationResult.Errors);

    try
    {
        var createdPost = await postService.CreatePostAsync(dto);
        return Results.Created($"/posts/{createdPost.Id}", createdPost);
    }
    catch (Exception ex)
    {
        return Results.BadRequest(ex.Message);
    }
});

app.MapGet("/posts", async (IUnitOfWork uow) =>
{
    var posts = await uow.Posts.GetAllAsync();
    var postDtos = posts.Select(p => new PostDto
    {
        Id = p.Id,
        Title = p.Title
    }).ToList();

    return Results.Ok(postDtos);
});

app.MapGet("/posts/{id}", async (int id, IUnitOfWork uow) =>
{
    var post = await uow.Posts.GetByIdAsync(id);
    if (post is null)
        return Results.NotFound();

    var postDto = new PostDto
    {
        Id = post.Id,
        Title = post.Title
    };

    return Results.Ok(postDto);
});

app.MapPost("/assign-post", async (
    AssignPostDto dto,
    IPersonService personService,
    IValidator<AssignPostDto> validator) =>
{
    var result = await validator.ValidateAsync(dto);
    if (!result.IsValid)
        return Results.BadRequest(result.Errors);

    try
    {
        await personService.AssignPostAsync(dto.PersonId, dto.PostId);
        return Results.Ok();
    }
    catch (Exception ex)
    {
        return Results.BadRequest(ex.Message);
    }
});


app.Run();
