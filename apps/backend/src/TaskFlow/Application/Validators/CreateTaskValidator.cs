using FluentValidation;
using TaskFlow.Application.UseCases;

namespace TaskFlow.Application.Validators;

/// <summary>Validates <see cref="CreateTaskCommand"/> input before the handler runs.</summary>
public sealed class CreateTaskValidator : AbstractValidator<CreateTaskCommand>
{
    /// <summary>Initializes the validation rules.</summary>
    public CreateTaskValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.DueDate)
            .GreaterThan(DateTimeOffset.UtcNow)
            .When(x => x.DueDate.HasValue)
            .WithMessage("Due date must be in the future.");
    }
}
