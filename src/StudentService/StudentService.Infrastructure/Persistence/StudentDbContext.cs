using Microsoft.EntityFrameworkCore;
namespace StudentService.Infrastructure.Persistence;
public sealed class StudentDbContext(DbContextOptions<StudentDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(StudentDbContext).Assembly);
    }
}