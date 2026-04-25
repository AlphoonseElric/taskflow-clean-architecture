using FluentValidation;
using TaskFlow.Application.UseCases;

namespace TaskFlow.Application.Validators;

/// <summary>Validates <see cref="UpdateTaskCommand"/> input before the handler runs.</summary>
public sealed class UpdateTaskValidator : AbstractValidator<UpdateTaskCommand>
{
    /// <summary>Initializes the validation rules.</summary>
    public UpdateTaskValidator()
    {
        // TaskId is injected from the route parameter in the controller, not validated here
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
    }
}
