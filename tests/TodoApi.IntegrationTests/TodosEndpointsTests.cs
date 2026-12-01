using System.Net;
using System.Net.Http.Json;
using TodoApi.Application.Todos;

namespace TodoApi.IntegrationTests;

public class TodosEndpointsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string BaseUrl = "/api/v1/todos";
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Health_ReturnsHealthy()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Create_ValidRequest_Returns201WithTodoAndLocation()
    {
        var response = await _client.PostAsJsonAsync(BaseUrl, new CreateTodoRequest("learn azure"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var todo = await response.Content.ReadFromJsonAsync<TodoDto>();
        Assert.NotNull(todo);
        Assert.NotEqual(Guid.Empty, todo.Id);
        Assert.Equal("learn azure", todo.Title);
        Assert.Equal($"{BaseUrl}/{todo.Id}", response.Headers.Location?.ToString());
    }

    [Fact]
    public async Task GetAll_AfterCreate_ContainsTheNewTodo()
    {
        var created = await CreateTodoAsync("list me");

        var todos = await _client.GetFromJsonAsync<List<TodoDto>>(BaseUrl);

        Assert.NotNull(todos);
        Assert.Contains(todos, t => t.Id == created.Id);
    }

    [Fact]
    public async Task Create_BlankTitle_Returns400()
    {
        var response = await _client.PostAsJsonAsync(BaseUrl, new CreateTodoRequest(""));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("title", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Delete_ExistingTodo_Returns204AndRemovesIt()
    {
        var created = await CreateTodoAsync("delete me");

        var response = await _client.DeleteAsync($"{BaseUrl}/{created.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var todos = await _client.GetFromJsonAsync<List<TodoDto>>(BaseUrl);
        Assert.NotNull(todos);
        Assert.DoesNotContain(todos, t => t.Id == created.Id);
    }

    [Fact]
    public async Task Delete_UnknownId_Returns404WithoutStackTrace()
    {
        var response = await _client.DeleteAsync($"{BaseUrl}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("not found", body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("StackTrace", body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("   at ", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Delete_MalformedId_Returns404()
    {
        var response = await _client.DeleteAsync($"{BaseUrl}/not-a-guid");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private async Task<TodoDto> CreateTodoAsync(string title)
    {
        var response = await _client.PostAsJsonAsync(BaseUrl, new CreateTodoRequest(title));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<TodoDto>())!;
    }
}