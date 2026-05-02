using Application.Abstractions;
using MediatR;

namespace Application.Tasks.Commands.DeleteTask;

public sealed class DeleteTaskCommandHandler(
    ITaskRepository taskRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteTaskCommand, DeleteTaskResult>
{
    public async Task<DeleteTaskResult> Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        var taskItem = await taskRepository.GetByIdAsync(request.Id, cancellationToken);
        if (taskItem is null || taskItem.IsDeleted)
        {
            return new DeleteTaskResult
            {
                ErrorCode = "task_not_found",
                ErrorMessage = "Task does not exist."
            };
        }

        taskItem.IsDeleted = true;
        taskItem.UpdatedAt = DateTime.UtcNow;

        taskRepository.Update(taskItem);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new DeleteTaskResult
        {
            IsSuccess = true
        };
    }
}
