namespace Application.Tasks.Queries.GetTasksForUser;

public sealed class GetTasksForUserResult
{
    public bool IsSuccess { get; init; }

    public string? ErrorCode { get; init; }

    public string? ErrorMessage { get; init; }

    public IReadOnlyList<GetTasksForUserTaskDto>? Tasks { get; init; }
}

public sealed class GetTasksForUserTaskDto
{
    public Guid Id { get; init; }

    public string Title { get; init; } = string.Empty;

    public string? Description { get; init; }

    public int Status { get; init; }

    public int Priority { get; init; }

    public DateTime? DueDate { get; init; }

    public DateTime CreatedAt { get; init; }

    public Guid UserId { get; init; }
}
