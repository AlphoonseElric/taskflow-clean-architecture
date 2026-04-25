namespace TaskFlow.Application.DTOs;

/// <summary>Returned by operations that create or modify resources.</summary>
public sealed record OperationResponse<T>(T Id, string Message);

/// <summary>Confirmation response for operations that don't return data.</summary>
public sealed record ConfirmationResponse(bool Success, string Message);