using Application.Abstractions;
using Domain.Entities;
using Domain.Enums;
using MediatR;

namespace Application.Tasks.Commands.CreateTask;

public sealed class CreateTaskCommandHandler(
    ITaskRepository taskRepository,
    IUnitOfWork unitOfWork,
    IUserRepository userRepository) : IRequestHandler<CreateTaskCommand, CreateTaskResult>
{
    public async Task<CreateTaskResult> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return new CreateTaskResult
            {
                ErrorCode = "validation_error",
                ErrorMessage = "Title is required."
            };
        }

        if (!Enum.IsDefined(typeof(Domain.Enums.TaskStatus), request.Status) ||
            !Enum.IsDefined(typeof(TaskPriority), request.Priority))
        {
            return new CreateTaskResult
            {
                ErrorCode = "validation_error",
                ErrorMessage = "Invalid status or priority."
            };
        }

        var user = await userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
        {
            return new CreateTaskResult
            {
                ErrorCode = "user_not_found",
                ErrorMessage = "User does not exist."
            };
        }

        var taskItem = new TaskItem
        {
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            Status = (Domain.Enums.TaskStatus)request.Status,
            Priority = (TaskPriority)request.Priority,
            DueDate = request.DueDate,
            UserId = request.UserId
        };

        await taskRepository.AddAsync(taskItem, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateTaskResult
        {
            IsSuccess = true,
            TaskId = taskItem.Id,
            Title = taskItem.Title,
            Description = taskItem.Description,
            Status = (int)taskItem.Status,
            Priority = (int)taskItem.Priority,
            DueDate = taskItem.DueDate,
            CreatedAt = taskItem.CreatedAt,
            UserId = taskItem.UserId
        };
    }
}
