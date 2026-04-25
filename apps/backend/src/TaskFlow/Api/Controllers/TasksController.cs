using Microsoft.AspNetCore.Authorization;
using TaskFlow.Api.Mapping;
using TaskFlow.Application.Common;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.UseCases;
using TaskFlow.Domain.ValueObjects;

namespace TaskFlow.Api.Controllers;

/// <summary>Manages task CRUD operations for authenticated users.</summary>
[ApiController]
[Route("api/tasks")]
[Authorize]
public sealed class TasksController : ControllerBase
{
    /// <summary>Retrieves paginated tasks for the current user with optional status filtering.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<TaskResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTasks(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] TaskItemStatus? status = null,
        [FromServices] GetTasksHandler handler = default!,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(handler);
        var result = await handler.HandleAsync(new GetTasksQuery(status, page, pageSize), ct);
        return result.IsSuccess ? Ok(result.Value) : result.Error.ToActionResult();
    }

    /// <summary>Retrieves a single task by ID (ownership-restricted).</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTaskById(
        Guid id,
        [FromServices] GetTaskByIdHandler handler,
        CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(handler);
        var result = await handler.HandleAsync(new GetTaskByIdQuery(id), ct);
        return result.IsSuccess ? Ok(result.Value) : result.Error.ToActionResult();
    }

    /// <summary>Creates a new task for the current user.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(OperationResponse<Guid>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateTask(
        CreateTaskCommand command,
        [FromServices] CreateTaskHandler handler,
        CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(handler);
        var result = await handler.HandleAsync(command, ct);
        return result.IsSuccess
            ? Created($"api/tasks/{result.Value}", new OperationResponse<Guid>(result.Value, "Task created successfully"))
            : result.Error.ToActionResult();
    }

    /// <summary>Updates a task (ownership-restricted).</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ConfirmationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateTask(
        Guid id,
        UpdateTaskCommand command,
        [FromServices] UpdateTaskHandler handler,
        CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(command);
        ArgumentNullException.ThrowIfNull(handler);
        var result = await handler.HandleAsync(command with { TaskId = id }, ct);
        return result.IsSuccess
            ? Ok(new ConfirmationResponse(true, "Task updated successfully"))
            : result.Error.ToActionResult();
    }

    /// <summary>Deletes a task (ownership-restricted).</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ConfirmationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTask(
        Guid id,
        [FromServices] DeleteTaskHandler handler,
        CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(handler);
        var result = await handler.HandleAsync(new DeleteTaskCommand(id), ct);
        return result.IsSuccess
            ? Ok(new ConfirmationResponse(true, "Task deleted successfully"))
            : result.Error.ToActionResult();
    }
}
