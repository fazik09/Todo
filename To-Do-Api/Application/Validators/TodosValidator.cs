using FluentValidation;
using To_Do_Api.Application.Commands;
using To_Do_Api.Domain.Entities;
using To_Do_Api.Presentation.RequestModels;

namespace To_Do_Api.Application.Validators;

public class TodosValidator : AbstractValidator<TodoItemRequest>
{
    public TodosValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required")
            .Length(2, 100)
            .WithMessage("Title must be between 2 and 100 characters")
            .Matches(@"^[a-zA-Z0-9\s\-,!?]+$")
            .WithMessage("Title contains invalid characters");
        RuleFor(x => x.Description)
            .MaximumLength(500)
            .WithMessage("Description cannot exceed 500 characters")
            .When(x => !string.IsNullOrEmpty(x.Description)) // Проверка только если поле не пустое
            .Matches(@"^[\w\s\-.,!?()]+$")
            .WithMessage("Description contains invalid characters");
    }
}