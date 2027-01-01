using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StudentService.Infrastructure.Persistence;
namespace StudentService.Infrastructure;
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connection = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Missing DefaultConnection");
        services.AddDbContext<StudentDbContext>(options => options.UseSqlServer(connection, sql => sql.EnableRetryOnFailure()));
        return services;
    }
}