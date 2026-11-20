namespace Healthcare.Domain.Entities;

public class ChatSession
{
    public int ChatSessionId { get; set; }

    public int PatientId { get; set; }

    public DateTime StartedAt { get; set; } = DateTime.UtcNow;

    public DateTime? EndedAt { get; set; }

    public string Status { get; set; } = "Active";

    public string? Summary { get; set; }

    public PatientProfile Patient { get; set; } = null!;

    public ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
}