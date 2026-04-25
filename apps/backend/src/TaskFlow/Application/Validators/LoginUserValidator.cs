using FluentValidation;
using TaskFlow.Application.UseCases;

namespace TaskFlow.Application.Validators;

/// <summary>Validates <see cref="LoginUserCommand"/> input before the handler runs.</summary>
public sealed class LoginUserValidator : AbstractValidator<LoginUserCommand>
{
    /// <summary>Initializes the validation rules.</summary>
    public LoginUserValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}
