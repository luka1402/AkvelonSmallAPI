using AkvelonSmallAPI.src.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

public static class TestDbContextFactory
{
    public static AppDbContext Create()
    {
        
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.Test.json")
            .Build();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
            .Options;

        var context = new AppDbContext(options);

        
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();

        return context;
    }
}
