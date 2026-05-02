using Application.Abstractions;
using Domain.Enums;
using MediatR;

namespace Application.Tasks.Commands.UpdateTask;

public sealed class UpdateTaskCommandHandler(
    ITaskRepository taskRepository,
    IUnitOfWork unitOfWork,
    IUserRepository userRepository) : IRequestHandler<UpdateTaskCommand, UpdateTaskResult>
{
    public async Task<UpdateTaskResult> Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return new UpdateTaskResult
            {
                ErrorCode = "validation_error",
                ErrorMessage = "Title is required."
            };
        }

        if (!Enum.IsDefined(typeof(Domain.Enums.TaskStatus), request.Status) ||
            !Enum.IsDefined(typeof(TaskPriority), request.Priority))
        {
            return new UpdateTaskResult
            {
                ErrorCode = "validation_error",
                ErrorMessage = "Invalid status or priority."
            };
        }

        var taskItem = await taskRepository.GetByIdAsync(request.Id, cancellationToken);
        if (taskItem is null)
        {
            return new UpdateTaskResult
            {
                ErrorCode = "task_not_found",
                ErrorMessage = "Task does not exist."
            };
        }

        var user = await userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
        {
            return new UpdateTaskResult
            {
                ErrorCode = "user_not_found",
                ErrorMessage = "User does not exist."
            };
        }

        taskItem.Title = request.Title.Trim();
        taskItem.Description = request.Description?.Trim();
        taskItem.Status = (Domain.Enums.TaskStatus)request.Status;
        taskItem.Priority = (TaskPriority)request.Priority;
        taskItem.DueDate = request.DueDate;
        taskItem.UserId = request.UserId;
        taskItem.UpdatedAt = DateTime.UtcNow;

        taskRepository.Update(taskItem);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new UpdateTaskResult
        {
            IsSuccess = true,
            TaskId = taskItem.Id,
            Title = taskItem.Title,
            Description = taskItem.Description,
            Status = (int)taskItem.Status,
            Priority = (int)taskItem.Priority,
            DueDate = taskItem.DueDate,
            CreatedAt = taskItem.CreatedAt,
            UpdatedAt = taskItem.UpdatedAt,
            UserId = taskItem.UserId
        };
    }
}
