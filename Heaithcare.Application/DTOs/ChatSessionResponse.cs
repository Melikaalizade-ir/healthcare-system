namespace Healthcare.Application.DTOs;

public class ChatSessionResponse
{
    public int ChatSessionId { get; set; }

    public DateTime StartedAt { get; set; }

    public DateTime? EndedAt { get; set; }

    public string Status { get; set; } = string.Empty;

    public string? Summary { get; set; }

    public int MessageCount { get; set; }
}