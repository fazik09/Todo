using To_Do_Api.Domain.Entities;
using FluentValidation;
using To_Do_Api.Presentation.RequestModels;

namespace To_Do_Api.Application.Validators;

public class UserValidator : AbstractValidator<RegisterRequest>
{
    public UserValidator ()
    {
        RuleFor(u => u.Username)
            .NotEmpty()
            .EmailAddress();
        RuleFor(u => u.Password)
            .Length(8, 8)
            .WithMessage("Title must be 8 characters")
            .Matches(@"^[a-zA-Z0-9\s\-,!?]+$")
            .WithMessage("Title contains invalid characters");
    }
}