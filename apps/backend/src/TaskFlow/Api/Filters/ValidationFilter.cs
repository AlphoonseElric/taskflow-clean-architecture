using FluentValidation;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TaskFlow.Api.Filters;

/// <summary>Action filter that validates command/query arguments before handler execution.</summary>
public sealed class ValidationFilter : IAsyncActionFilter
{
    /// <summary>Validates all action arguments against registered FluentValidation validators.</summary>
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(next);

        var validationFailures = new List<string>();

        foreach (var argument in context.ActionArguments.Values)
        {
            if (argument is null)
                continue;

            var argumentType = argument.GetType();
            var validatorType = typeof(IValidator<>).MakeGenericType(argumentType);

            if (context.HttpContext.RequestServices.GetService(validatorType) is not IValidator validator)
                continue;

            dynamic validationContext = Activator.CreateInstance(
                typeof(ValidationContext<>).MakeGenericType(argumentType), argument)!;

            dynamic result = await validator.ValidateAsync(validationContext, context.HttpContext.RequestAborted).ConfigureAwait(false);

            if (!result.IsValid)
            {
                foreach (var error in result.Errors)
                    validationFailures.Add($"{error.PropertyName}: {error.ErrorMessage}");
            }
        }

        if (validationFailures.Count > 0)
        {
            context.Result = new ObjectResult(new ProblemDetails
            {
                Title = "Validation failed",
                Detail = string.Join("; ", validationFailures),
                Status = StatusCodes.Status400BadRequest,
            })
            {
                StatusCode = StatusCodes.Status400BadRequest,
            };
            return;
        }

        await next().ConfigureAwait(false);
    }
}
