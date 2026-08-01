using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using StarterApp.Database.Models;

namespace StarterApp.Database.Data;

public class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured)
        {
            return;
        }

        // gets the database connection
        var connectionString =
            Environment.GetEnvironmentVariable("CONNECTION_STRING");

        if (string.IsNullOrEmpty(connectionString))
        {
            var assembly = Assembly.GetExecutingAssembly();

            using var stream = assembly.GetManifestResourceStream(
                "StarterApp.Database.appsettings.json");

            var config = new ConfigurationBuilder()
                .AddJsonStream(stream)
                .Build();

            connectionString =
                config.GetConnectionString("DevelopmentConnection");
        }

        // connects to the postgres database
        optionsBuilder.UseNpgsql(connectionString);
    }

    public DbSet<Role> Roles { get; set; }

    public DbSet<User> Users { get; set; }

    public DbSet<UserRole> UserRoles { get; set; }

    // items table
    public DbSet<Item> Items { get; set; }

    // rentals table
    public DbSet<Rental> Rentals { get; set; }

    // reviews table
    public DbSet<Review> Reviews { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // user table setup
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(user => user.Email)
                .IsUnique();

            entity.Property(user => user.Email)
                .HasMaxLength(255);

            entity.Property(user => user.FirstName)
                .HasMaxLength(100);

            entity.Property(user => user.LastName)
                .HasMaxLength(100);

            entity.Property(user => user.PasswordHash)
                .HasMaxLength(255);

            entity.Property(user => user.PasswordSalt)
                .HasMaxLength(255);
        });

        // role table setup
        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasIndex(role => role.Name)
                .IsUnique();

            entity.Property(role => role.Name)
                .HasMaxLength(100);

            entity.Property(role => role.Description)
                .HasMaxLength(500);
        });

        // user role table setup
        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasIndex(userRole => new
            {
                userRole.UserId,
                userRole.RoleId
            })
            .IsUnique();

            entity.HasOne(userRole => userRole.User)
                .WithMany(user => user.UserRoles)
                .HasForeignKey(userRole => userRole.UserId);

            entity.HasOne(userRole => userRole.Role)
                .WithMany(role => role.UserRoles)
                .HasForeignKey(userRole => userRole.RoleId);
        });

        // item table setup
        modelBuilder.Entity<Item>(entity =>
        {
            entity.Property(item => item.Title)
                .HasMaxLength(150);

            entity.Property(item => item.Description)
                .HasMaxLength(1000);

            entity.Property(item => item.Category)
                .HasMaxLength(100);

            entity.Property(item => item.LocationName)
                .HasMaxLength(200);

            // connects the item to its owner
            entity.HasOne(item => item.Owner)
                .WithMany()
                .HasForeignKey(item => item.OwnerId);
        });

        // rental table setup
        modelBuilder.Entity<Rental>(entity =>
        {
            entity.Property(rental => rental.Status)
                .HasMaxLength(50);

            entity.HasOne(rental => rental.Item)
                .WithMany()
                .HasForeignKey(rental => rental.ItemId);

            entity.HasOne(rental => rental.Borrower)
                .WithMany()
                .HasForeignKey(rental => rental.BorrowerId);

            entity.HasOne(rental => rental.Owner)
                .WithMany()
                .HasForeignKey(rental => rental.OwnerId);
        });

        // review table setup
        modelBuilder.Entity<Review>(entity =>
        {
            entity.Property(review => review.Comment)
                .HasMaxLength(1000);

            entity.HasOne(review => review.Rental)
                .WithMany()
                .HasForeignKey(review => review.RentalId);

            entity.HasOne(review => review.Reviewer)
                .WithMany()
                .HasForeignKey(review => review.ReviewerId);
        });
    }
}