using MediatR;

namespace Application.Tasks.Commands.CreateTask;

public sealed record CreateTaskCommand(
    string Title,
    string? Description,
    int Status,
    int Priority,
    DateTime? DueDate,
    Guid UserId) : IRequest<CreateTaskResult>;
