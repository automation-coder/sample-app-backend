using Microsoft.AspNetCore.Mvc;
using TodoApi.Application.Todos;

namespace TodoApi.Api.Controllers;

[ApiController]
[Route("api/v1/todos")]
public class TodosController(ITodoService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TodoDto>>> GetAll(CancellationToken ct) =>
        Ok(await service.GetAllAsync(ct));

    [HttpPost]
    public async Task<ActionResult<TodoDto>> Create(CreateTodoRequest request, CancellationToken ct)
    {
        var created = await service.CreateAsync(request, ct);
        return Created($"/api/v1/todos/{created.Id}", created);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await service.DeleteAsync(id, ct);
        return NoContent();
    }
}