namespace Otterwink.Domain.Entities.Chat
{
    public class Message : BaseEntity
    {
        public string Content { get; private set; } = string.Empty;
        public DateTime SentAt { get; private set; } = DateTime.UtcNow;
        public MessageRole Role { get; private set; }
        public Conversation? Conversation { get; private set; }
        public Guid ConversationId { get; private set; }

        protected Message() { }

        internal Message(string content, MessageRole role)
        {
            Content = content;
            Role = role;
        }

        public static Message CreateUserMessage(string content) => new(content, MessageRole.User);
        public static Message CreateAssistantMessage(string content) => new(content, MessageRole.Assistant);
        public static Message CreateSystemMessage(string content) => new(content, MessageRole.System);
    }
}
