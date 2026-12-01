using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TodoApi.Application.Todos;
using TodoApi.Infrastructure.Persistence;

namespace TodoApi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<AppDbContext>(o =>
            o.UseSqlServer(config.GetConnectionString("Default"),
                sql => sql.EnableRetryOnFailure()));   // resilience for transient Azure SQL errors
        services.AddScoped<ITodoRepository, TodoRepository>();
        services.AddHealthChecks().AddDbContextCheck<AppDbContext>("database");
        return services;
    }
}