using Otterwink.Domain.Entities.Identity;

namespace Otterwink.Domain.Entities.Chat
{
    public class Conversation : BaseEntity
    {
        private readonly List<Message> _messages = [];

        public string Title { get; private set; } = string.Empty;
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public IReadOnlyList<Message> Messages => _messages.AsReadOnly();
        public User? Owner { get; private set; }
        public Guid OwnerId { get; private set; }

        protected Conversation() 
        { 
        }

        public Conversation(Guid ownerId, string title)
        {
            Title = title;
            OwnerId = ownerId;
        }

        public void AddAssistantMessage(string messageContent)
        {
            Message assistantMessage = new(messageContent, MessageRole.Assistant);
            AddMessage(assistantMessage);
        }

        public void AddUserMessage(string messageContent)
        {
            Message userMessage = new(messageContent, MessageRole.User);
            AddMessage(userMessage);
        }

        public void AddSystemMessage(string messageContent)
        {
            Message systemMessage = new(messageContent, MessageRole.System);
            AddMessage(systemMessage);
        }

        public void AddMessage(Message message)
        {
            _messages.Add(message);
        }
    }
}
