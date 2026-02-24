using MediatR;
using Otterwink.Application.Mappings.Chat;
using Otterwink.Domain.Entities.Chat;
using Otterwink.Domain.Interfaces;
using Otterwink.Domain.Interfaces.AI;
using Otterwink.Domain.Interfaces.AI.Generation;
using Otterwink.Domain.Interfaces.Chat;

namespace Otterwink.Application.UseCases.Chat.StartConversation
{ 
    public class StartConversationHandler(IChatRepository repository, ILLMGateway llmGateway, IUnitOfWork uow) : IRequestHandler<StartConversationCommand, StartConversationResponse>
    {
        public async Task<StartConversationResponse> Handle(StartConversationCommand command, CancellationToken cancellationToken)
        {
            Message userMessage = Message.CreateUserMessage(command.MessageContent);

            GenerateContentRequest genereateRequest = new()
            {
                MaxOutputTokens = 800,
                UserMessage = command.MessageContent,
                Persona = AssistantPersona.BaseAssistant
            };

            Task<string> titleTask = llmGateway.GenerateTitleAsync(command.MessageContent);
            Task<string> aiResponseTask = llmGateway.GenerateResponseAsync(genereateRequest);

            await Task.WhenAll(titleTask, aiResponseTask);

            string conversationTitle = titleTask.IsCompletedSuccessfully ? titleTask.Result : "Nova conversa";

            Conversation newConversation = new(command.UserId, conversationTitle);
            newConversation.AddMessage(userMessage);

            Message resultMessage = Message.CreateAssistantMessage(aiResponseTask.Result);
            newConversation.AddMessage(resultMessage);

            await repository.AddConversationAsync(newConversation);
            await uow.CommitAsync(cancellationToken);

            return new StartConversationResponse(newConversation.Id, resultMessage.ToSummary());
        }
    }
}
