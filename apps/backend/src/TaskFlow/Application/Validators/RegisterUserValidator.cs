using FluentValidation;
using TaskFlow.Application.UseCases;

namespace TaskFlow.Application.Validators;

/// <summary>Validates <see cref="RegisterUserCommand"/> input before the handler runs.</summary>
public sealed class RegisterUserValidator : AbstractValidator<RegisterUserCommand>
{
    /// <summary>Initializes the validation rules.</summary>
    public RegisterUserValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(320);

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(100);
    }
}
