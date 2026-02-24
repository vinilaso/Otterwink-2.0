using Otterwink.Application.DTOs.Chat;
using Otterwink.Domain.Entities.Chat;
using System.Diagnostics.CodeAnalysis;

namespace Otterwink.Application.Mappings.Chat
{
    public static class ConversationMappings
    {
        [return: NotNullIfNotNull(nameof(conversation))]
        public static ConversationSummary? ToSummary(this Conversation? conversation)
        {
            if (conversation is null) return null;
            return new ConversationSummary(conversation.Id, conversation.Title, conversation.CreatedAt);
        }
    }
}
