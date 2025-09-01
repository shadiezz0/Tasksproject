using Microsoft.EntityFrameworkCore;
using Tasksproject.Models;

namespace Tasksproject.Data
{
    public class TaskDbContext : DbContext
    {
        //create constructor    
        public TaskDbContext(DbContextOptions<TaskDbContext> options) : base(options)
        {
        }
        //create DbSet  
        public DbSet<TaskItem> Tasks { get; set; } = null!;

        //fluent API configuration
        //composed key, default values, relationships, etc. more complex configurations
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TaskItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(1000);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
                
                // Add a query filter to exclude soft-deleted items by default
                entity.HasQueryFilter(e => !e.IsDeleted);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}