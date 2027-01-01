using Microsoft.EntityFrameworkCore;
namespace CourseService.Infrastructure.Persistence;
public sealed class CourseDbContext(DbContextOptions<CourseDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CourseDbContext).Assembly);
    }
}