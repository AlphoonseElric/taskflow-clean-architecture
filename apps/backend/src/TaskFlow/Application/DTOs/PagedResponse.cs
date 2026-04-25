namespace TaskFlow.Application.DTOs;

/// <summary>Wraps a paginated list of items with total-count metadata.</summary>
/// <typeparam name="T">The item type.</typeparam>
public sealed record PagedResponse<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int Page,
    int PageSize);
