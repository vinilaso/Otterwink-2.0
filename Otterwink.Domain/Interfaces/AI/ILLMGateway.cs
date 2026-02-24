using Otterwink.Domain.Interfaces.AI.Generation;

namespace Otterwink.Domain.Interfaces.AI
{
    public interface ILLMGateway
    {
        Task<string> GenerateResponseAsync(GenerateContentRequest request);
        Task<string> GenerateTitleAsync(string userMessage);
    }
}
