using FluentValidation;
using TodoApi.Application.Common;
using TodoApi.Application.Todos;
using TodoApi.Domain.Entities;

namespace TodoApi.UnitTests.Todos;

public class TodoServiceTests
{
    private readonly FakeTodoRepository _repo = new();
    private readonly TodoService _sut;

    public TodoServiceTests() =>
        _sut = new TodoService(_repo, new CreateTodoRequestValidator());

    [Fact]
    public async Task CreateAsync_ValidRequest_TrimsTitleAndSaves()
    {
        var result = await _sut.CreateAsync(new CreateTodoRequest("  buy milk  "), CancellationToken.None);

        Assert.Equal("buy milk", result.Title);
        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.False(result.IsDone);
        var saved = Assert.Single(_repo.Items);
        Assert.Equal(result.Id, saved.Id);
    }

    [Fact]
    public async Task CreateAsync_TitleOfExactly200Chars_Succeeds()
    {
        var result = await _sut.CreateAsync(new CreateTodoRequest(new string('a', 200)), CancellationToken.None);

        Assert.Equal(200, result.Title.Length);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateAsync_BlankTitle_ThrowsValidationAndSavesNothing(string title)
    {
        await Assert.ThrowsAsync<ValidationException>(() =>
            _sut.CreateAsync(new CreateTodoRequest(title), CancellationToken.None));

        Assert.Empty(_repo.Items);
    }

    [Fact]
    public async Task CreateAsync_TitleLongerThan200Chars_ThrowsValidationAndSavesNothing()
    {
        await Assert.ThrowsAsync<ValidationException>(() =>
            _sut.CreateAsync(new CreateTodoRequest(new string('a', 201)), CancellationToken.None));

        Assert.Empty(_repo.Items);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllTodosAsDtos()
    {
        _repo.Items.Add(new TodoItem { Id = Guid.NewGuid(), Title = "first" });
        _repo.Items.Add(new TodoItem { Id = Guid.NewGuid(), Title = "second", IsDone = true });

        var result = await _sut.GetAllAsync(CancellationToken.None);

        Assert.Equal(2, result.Count);
        Assert.Contains(result, t => t.Title == "second" && t.IsDone);
    }

    [Fact]
    public async Task DeleteAsync_ExistingTodo_RemovesIt()
    {
        var item = new TodoItem { Id = Guid.NewGuid(), Title = "delete me" };
        _repo.Items.Add(item);

        await _sut.DeleteAsync(item.Id, CancellationToken.None);

        Assert.Empty(_repo.Items);
    }

    [Fact]
    public async Task DeleteAsync_UnknownId_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() =>
            _sut.DeleteAsync(Guid.NewGuid(), CancellationToken.None));
    }
}