using BlogHub_API.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlogHub_API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Post> Posts { get; set; }
    public DbSet<Comment> Comments { get; set; }
    public DbSet<Category> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Prevent multiple users from having the same username.
        modelBuilder.Entity<User>()
            .HasIndex(u => u.UserName)
            .IsUnique();

        modelBuilder.Entity<Category>().HasData(
            new Category { CategoryID = 1, CategoryName = "Fitness" },
            new Category { CategoryID = 2, CategoryName = "Fashion" },
            new Category { CategoryID = 3, CategoryName = "Health" },
            new Category { CategoryID = 4, CategoryName = "Technology" },
            new Category { CategoryID = 5, CategoryName = "Travel" },
            new Category { CategoryID = 6, CategoryName = "Food" },
            new Category { CategoryID = 7, CategoryName = "Education" },
            new Category { CategoryID = 8, CategoryName = "Business" },
            new Category { CategoryID = 9, CategoryName = "Lifestyle" },
            new Category { CategoryID = 10, CategoryName = "Science" }
        );

        // Prevent multiple cascade delete paths in SQL Server.
        modelBuilder.Entity<Comment>()
            .HasOne(c => c.User)
            .WithMany(u => u.Comments)
            .HasForeignKey(c => c.UserID)
            .OnDelete(DeleteBehavior.NoAction);
    }
}