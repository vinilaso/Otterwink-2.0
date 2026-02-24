using Otterwink.Application.DTOs.Chat;
using Otterwink.Domain.Entities.Chat;
using Otterwink.Domain.Interfaces.AI.Enums;
using Otterwink.Domain.Interfaces.AI.Generation;
using System.Diagnostics.CodeAnalysis;

namespace Otterwink.Application.Mappings.Chat
{
    public static class MessageMappings
    {
        [return: NotNullIfNotNull(nameof(message))]
        public static MessageSummary? ToSummary(this Message? message)
        {
            if (message is null) return null;
            return new MessageSummary(message.Id, message.Content, message.Role.ToString().ToLower(), message.SentAt);
        }

        [return: NotNullIfNotNull(nameof(message))]
        public static ChatContextMessage? ToContextMessage(this Message? message)
        {
            if (message is null) return null;
            return new ChatContextMessage(message.Role.ToContextRole(), message.Content);
        }

        public static ChatContextMessageRole ToContextRole(this MessageRole role)
        {
            return role == MessageRole.Assistant 
                ? ChatContextMessageRole.Assistant 
                : ChatContextMessageRole.User;
        }
    }
}
