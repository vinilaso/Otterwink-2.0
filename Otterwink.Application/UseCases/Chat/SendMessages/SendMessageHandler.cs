using MediatR;
using Otterwink.Application.Interfaces.Chat;
using Otterwink.Application.Mappings.Chat;
using Otterwink.Domain.Entities.Chat;
using Otterwink.Domain.Exceptions.Entities;
using Otterwink.Domain.Interfaces;
using Otterwink.Domain.Interfaces.AI;
using Otterwink.Domain.Interfaces.AI.Generation;
using Otterwink.Domain.Interfaces.Chat;

namespace Otterwink.Application.UseCases.Chat.SendMessages
{
    public class SendMessageHandler(IChatRepository repository, IChatReadService service, ILLMGateway llmGateway, IUnitOfWork uow) : IRequestHandler<SendMessageCommand, SendMessageResponse>
    {
        public async Task<SendMessageResponse> Handle(SendMessageCommand command, CancellationToken cancellationToken)
        {
            Conversation conversation = await repository.GetConversationByIdAsync(command.ConversationId)
                ?? throw GetConversationNotFoundException(command.ConversationId);

            if (conversation.OwnerId != command.SenderId)
                throw GetConversationNotFoundException(command.ConversationId);

            conversation.AddUserMessage(command.MessageContent);

            GenerateContentRequest generateContentRequest = new()
            {
                MaxOutputTokens = 800,
                UserMessage = command.MessageContent,
                Persona = AssistantPersona.BaseAssistant,
                History = await service.GetConversationContextAsync(command.SenderId, conversation.Id)
            };

            string assistantResponse = await llmGateway.GenerateResponseAsync(generateContentRequest);

            Message assistantMessage = Message.CreateAssistantMessage(assistantResponse);
            conversation.AddMessage(assistantMessage);

            await uow.CommitAsync(cancellationToken);

            return new SendMessageResponse(assistantMessage.ToSummary());
        }

        private static EntityNotFoundException<Conversation> GetConversationNotFoundException(Guid conversationId)
        {
            return new EntityNotFoundException<Conversation>(conversationId);
        }
    }
}
