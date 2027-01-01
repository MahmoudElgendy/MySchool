using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using CourseService.Infrastructure.Persistence;
namespace CourseService.Infrastructure;
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connection = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Missing DefaultConnection");
        services.AddDbContext<CourseDbContext>(options => options.UseSqlServer(connection, sql => sql.EnableRetryOnFailure()));
        return services;
    }
}