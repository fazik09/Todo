using To_Do_Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace To_Do_Api.Infrastructure.Persistance;

public class TodoDbContext : DbContext
{
    public DbSet<TodoItem> TodoItems { get; set; }
    public DbSet<User> Users { get; set; }

    public TodoDbContext(DbContextOptions<TodoDbContext> options) : base(options)
    {
        
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TodoItem>().HasKey(t => t.Id);
        modelBuilder.Entity<User>().HasKey(u => u.Id);
    }
}