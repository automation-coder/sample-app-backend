using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TodoApi.Infrastructure.Persistence;

namespace TodoApi.IntegrationTests;

public class ApiFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = $"todos-{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            // replace the SQL Server registration with an in-memory database
            var options = services.Single(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
            services.Remove(options);
            services.AddDbContext<AppDbContext>(o => o.UseInMemoryDatabase(_dbName));
        });
    }
}