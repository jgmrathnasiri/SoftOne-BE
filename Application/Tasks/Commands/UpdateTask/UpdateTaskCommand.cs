using MediatR;

namespace Application.Tasks.Commands.UpdateTask;

public sealed record UpdateTaskCommand(
    Guid Id,
    string Title,
    string? Description,
    int Status,
    int Priority,
    DateTime? DueDate,
    Guid UserId) : IRequest<UpdateTaskResult>;
