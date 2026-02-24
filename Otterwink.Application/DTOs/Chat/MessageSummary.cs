namespace Otterwink.Application.DTOs.Chat
{
    public record MessageSummary(Guid Id, string Content, string Role, DateTime SentAt);
}
