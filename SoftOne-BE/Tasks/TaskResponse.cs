namespace SoftOne_BE.Tasks;

public sealed class TaskResponse
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int Status { get; set; }

    public int Priority { get; set; }

    public DateTime? DueDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public Guid UserId { get; set; }
}
