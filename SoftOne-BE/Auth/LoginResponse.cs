namespace SoftOne_BE.Auth;

public sealed class LoginResponse
{
    public bool IsAuthenticated { get; set; }

    public string Message { get; set; } = string.Empty;

    public Guid UserId { get; set; }
}
