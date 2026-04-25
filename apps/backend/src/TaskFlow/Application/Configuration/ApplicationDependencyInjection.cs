using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TaskFlow.Application.UseCases;
using TaskFlow.Application.Validators;

namespace TaskFlow.Application.Configuration;

/// <summary>Registers application-layer services and validators.</summary>
public static class ApplicationDependencyInjection
{
    /// <summary>Registers all handlers and FluentValidation validators from this assembly.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddScoped<RegisterUserHandler>();
        services.AddScoped<LoginUserHandler>();
        services.AddScoped<CreateTaskHandler>();
        services.AddScoped<GetTasksHandler>();
        services.AddScoped<GetTaskByIdHandler>();
        services.AddScoped<UpdateTaskHandler>();
        services.AddScoped<DeleteTaskHandler>();

        services.AddValidatorsFromAssemblyContaining<RegisterUserValidator>();

        return services;
    }
}
