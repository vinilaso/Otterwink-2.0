using Microsoft.EntityFrameworkCore;
using Otterwink.Application.DTOs.Chat;
using Otterwink.Application.Interfaces.Chat;
using Otterwink.Domain.Entities.Chat;
using Otterwink.Domain.Exceptions.Entities;
using Otterwink.Domain.Interfaces.AI.Enums;
using Otterwink.Domain.Interfaces.AI.Generation;

namespace Otterwink.Infrastructure.Database.Services.Chat
{
    public sealed class ChatReadService(ApplicationContext context) : IChatReadService
    {
        public async Task<IEnumerable<ChatContextMessage>> GetConversationContextAsync(Guid requestingUserId, Guid conversationId)
        {
            var result = await context.Conversations
                .AsNoTracking()
                .Where(c => c.Id == conversationId && c.OwnerId == requestingUserId)
                .Select(c => new
                {
                    Messages = c.Messages
                        .OrderBy(m => m.SentAt)
                        .Select(m => new ChatContextMessage(
                            m.Role == MessageRole.Assistant ? ChatContextMessageRole.Assistant : ChatContextMessageRole.User,
                            m.Content
                        ))
                })
                .FirstOrDefaultAsync();

            return result?.Messages ?? throw new EntityNotFoundException<Conversation>(conversationId);
        }

        public async Task<IEnumerable<ConversationSummary>> GetConversationSummariesAsync(Guid userId)
        {
            return await context.Conversations
                .AsNoTracking()
                .Where(c => c.OwnerId == userId)
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new ConversationSummary(c.Id, c.Title, c.CreatedAt))
                .ToListAsync();
        }

        public async Task<IEnumerable<MessageSummary>> GetMessageSummariesFromConversationAsync(Guid requestingUserId, Guid conversationId)
        {
            var result = await context.Conversations
                .AsNoTracking()
                .Where(c => c.Id == conversationId && c.OwnerId == requestingUserId)
                .Select(c => new
                {
                    Messages = c.Messages
                        .OrderBy(m => m.SentAt)
                        .Select(m => new MessageSummary(
                            m.Id,
                            m.Content,
                            m.Role.ToString().ToLower(),
                            m.SentAt
                        ))
                })
                .FirstOrDefaultAsync();

            return result?.Messages ?? throw new EntityNotFoundException<Conversation>(conversationId);
        }
    }
}
