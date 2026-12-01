using TodoApi.Domain.Entities;

namespace TodoApi.Application.Todos;

public record TodoDto(Guid Id, string Title, bool IsDone, DateTime CreatedAtUtc)
{
    public static TodoDto From(TodoItem t) => new(t.Id, t.Title, t.IsDone, t.CreatedAtUtc);
}

public record CreateTodoRequest(string Title);