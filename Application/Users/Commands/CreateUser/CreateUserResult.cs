namespace Application.Users.Commands.CreateUser;

public sealed class CreateUserResult
{
    public bool IsSuccess { get; init; }

    public string? ErrorCode { get; init; }

    public string? ErrorMessage { get; init; }

    public Guid? UserId { get; init; }

    public string? Username { get; init; }

    public string? Email { get; init; }

    public DateTime? CreatedAt { get; init; }
}
