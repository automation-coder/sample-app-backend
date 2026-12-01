using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TodoApi.Application.Todos;

namespace TodoApi.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<CreateTodoRequestValidator>();
        services.AddScoped<ITodoService, TodoService>();
        return services;
    }
}