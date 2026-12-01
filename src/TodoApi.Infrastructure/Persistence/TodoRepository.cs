using Microsoft.EntityFrameworkCore;
using TodoApi.Application.Todos;
using TodoApi.Domain.Entities;

namespace TodoApi.Infrastructure.Persistence;

public class TodoRepository(AppDbContext db) : ITodoRepository
{
    public async Task<IReadOnlyList<TodoItem>> GetAllAsync(CancellationToken ct) =>
        await db.Todos.AsNoTracking().OrderBy(t => t.Id).ToListAsync(ct);

    public Task<TodoItem?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.Todos.FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task AddAsync(TodoItem item, CancellationToken ct)
    {
        db.Todos.Add(item);
        await db.SaveChangesAsync(ct);
    }

    public async Task RemoveAsync(TodoItem item, CancellationToken ct)
    {
        db.Todos.Remove(item);
        await db.SaveChangesAsync(ct);
    }
}