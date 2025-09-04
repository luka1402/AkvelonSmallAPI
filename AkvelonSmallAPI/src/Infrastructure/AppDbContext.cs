using AkvelonSmallAPI.src.Domain;
using Microsoft.EntityFrameworkCore;

namespace AkvelonSmallAPI.src.Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Person> Persons { get; set; }
    public DbSet<Post> Posts { get; set; }
    public DbSet<PersonPost> PersonPosts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Person>()
             .HasIndex(p => new { p.FirstName, p.LastName })
             .IsUnique();

        modelBuilder.Entity<PersonPost>()
            .HasKey(pp => new { pp.PersonId, pp.PostId });

        modelBuilder.Entity<PersonPost>()
            .HasOne(pp => pp.Person)
            .WithMany(p => p.PersonPosts)
            .HasForeignKey(pp => pp.PersonId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PersonPost>()
            .HasOne(pp => pp.Post)
            .WithMany(p => p.PersonPosts)
            .HasForeignKey(pp => pp.PostId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}
