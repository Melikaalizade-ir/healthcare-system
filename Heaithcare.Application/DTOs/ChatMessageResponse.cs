namespace Healthcare.Application.DTOs;

public class ChatMessageResponse
{
    public int ChatMessageId { get; set; }

    public string SenderType { get; set; } = string.Empty;

    public string MessageText { get; set; } = string.Empty;

    public DateTime SentAt { get; set; }
}