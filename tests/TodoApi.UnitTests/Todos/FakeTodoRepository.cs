using TodoApi.Application.Todos;
using TodoApi.Domain.Entities;

namespace TodoApi.UnitTests.Todos;

internal sealed class FakeTodoRepository : ITodoRepository
{
    public List<TodoItem> Items { get; } = [];

    public Task<IReadOnlyList<TodoItem>> GetAllAsync(CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<TodoItem>>(Items.ToList());

    public Task<TodoItem?> GetByIdAsync(Guid id, CancellationToken ct) =>
        Task.FromResult(Items.FirstOrDefault(t => t.Id == id));

    public Task AddAsync(TodoItem item, CancellationToken ct)
    {
        if (item.Id == Guid.Empty) item.Id = Guid.NewGuid();   // EF does this in the real repo
        Items.Add(item);
        return Task.CompletedTask;
    }

    public Task RemoveAsync(TodoItem item, CancellationToken ct)
    {
        Items.Remove(item);
        return Task.CompletedTask;
    }
}