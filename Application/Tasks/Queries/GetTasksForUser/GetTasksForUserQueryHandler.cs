using Application.Abstractions;
using MediatR;

namespace Application.Tasks.Queries.GetTasksForUser;

public sealed class GetTasksForUserQueryHandler(
    ITaskRepository taskRepository,
    IUserRepository userRepository)
    : IRequestHandler<GetTasksForUserQuery, GetTasksForUserResult>
{
    public async Task<GetTasksForUserResult> Handle(
        GetTasksForUserQuery request,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
        {
            return new GetTasksForUserResult
            {
                ErrorCode = "user_not_found",
                ErrorMessage = "User does not exist."
            };
        }

        var items = await taskRepository.ListForUserAsync(request.UserId, cancellationToken);
        var tasks = items.Select(t => new GetTasksForUserTaskDto
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            Status = (int)t.Status,
            Priority = (int)t.Priority,
            DueDate = t.DueDate,
            CreatedAt = t.CreatedAt,
            UserId = t.UserId
        }).ToList();

        return new GetTasksForUserResult
        {
            IsSuccess = true,
            Tasks = tasks
        };
    }
}
