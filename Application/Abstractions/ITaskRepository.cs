using Domain.Entities;

namespace Application.Abstractions;

public interface ITaskRepository
{
    Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TaskItem>> ListForUserAsync(Guid userId, CancellationToken cancellationToken = default);

    void Update(TaskItem taskItem);

    Task AddAsync(TaskItem taskItem, CancellationToken cancellationToken = default);
}
