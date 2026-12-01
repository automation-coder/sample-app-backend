using FluentValidation;
using TodoApi.Application.Common;
using TodoApi.Domain.Entities;

namespace TodoApi.Application.Todos;

public interface ITodoService
{
    Task<IReadOnlyList<TodoDto>> GetAllAsync(CancellationToken ct);
    Task<TodoDto> CreateAsync(CreateTodoRequest request, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
}

public class TodoService(ITodoRepository repo, IValidator<CreateTodoRequest> validator) : ITodoService
{
    public async Task<IReadOnlyList<TodoDto>> GetAllAsync(CancellationToken ct) =>
        (await repo.GetAllAsync(ct)).Select(TodoDto.From).ToList();

    public async Task<TodoDto> CreateAsync(CreateTodoRequest request, CancellationToken ct)
    {
        await validator.ValidateAndThrowAsync(request, ct);
        var item = new TodoItem { Title = request.Title.Trim() };
        await repo.AddAsync(item, ct);
        return TodoDto.From(item);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var item = await repo.GetByIdAsync(id, ct)
                   ?? throw new NotFoundException($"Todo item with ID {id} is not found.");
        await repo.RemoveAsync(item, ct);
    }
}