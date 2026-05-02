namespace Application.Tasks.Commands.DeleteTask;

public sealed class DeleteTaskResult
{
    public bool IsSuccess { get; init; }

    public string? ErrorCode { get; init; }

    public string? ErrorMessage { get; init; }
}
