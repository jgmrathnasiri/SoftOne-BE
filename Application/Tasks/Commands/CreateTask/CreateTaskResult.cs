namespace Application.Tasks.Commands.CreateTask;

public sealed class CreateTaskResult
{
    public bool IsSuccess { get; init; }

    public string? ErrorCode { get; init; }

    public string? ErrorMessage { get; init; }

    public Guid? TaskId { get; init; }

    public string? Title { get; init; }

    public string? Description { get; init; }

    public int? Status { get; init; }

    public int? Priority { get; init; }

    public DateTime? DueDate { get; init; }

    public DateTime? CreatedAt { get; init; }

    public Guid? UserId { get; init; }
}
