namespace Healthcare.Domain.Entities;

public class ChatMessage
{
    public int ChatMessageId { get; set; }

    public int ChatSessionId { get; set; }

    public string SenderType { get; set; } = string.Empty;

    public string MessageText { get; set; } = string.Empty;

    public DateTime SentAt { get; set; } = DateTime.UtcNow;

    public ChatSession ChatSession { get; set; } = null!;
    public string MessageType { get; set; } = "Text";
}