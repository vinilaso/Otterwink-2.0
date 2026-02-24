using Otterwink.Domain.Interfaces.AI;

namespace Otterwink.Domain.Exceptions.AI
{
    public abstract class InvalidAssistantResponseException(string message) : Exception(message);

    public class InvalidAssistantResponseException<TGateway>(string message) : InvalidAssistantResponseException(BuildMessage(message))
        where TGateway : ILLMGateway
    {
        private static string BuildMessage(string message)
        {
            return $"LLM Gateway \"{typeof(TGateway).Name}\" failed to get a response. Message: {message}";
        }
    }
}
