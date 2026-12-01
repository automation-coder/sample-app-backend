using TodoApi.Domain.Entities;

namespace TodoApi.Application.Todos;

public interface ITodoRepository
{
    Task<IReadOnlyList<TodoItem>> GetAllAsync(CancellationToken ct);
    Task<TodoItem?> GetByIdAsync(Guid id, CancellationToken ct);
    Task AddAsync(TodoItem item, CancellationToken ct);
    Task RemoveAsync(TodoItem item, CancellationToken ct);
}