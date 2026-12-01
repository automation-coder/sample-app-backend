using FluentValidation;

namespace TodoApi.Application.Todos;

public class CreateTodoRequestValidator : AbstractValidator<CreateTodoRequest>
{
    public CreateTodoRequestValidator() =>
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
}