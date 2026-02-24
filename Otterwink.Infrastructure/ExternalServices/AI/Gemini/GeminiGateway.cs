using Google.GenAI;
using Google.GenAI.Types;
using Otterwink.Domain.Exceptions.AI;
using Otterwink.Domain.Interfaces.AI;
using Otterwink.Domain.Interfaces.AI.Generation;

namespace Otterwink.Infrastructure.ExternalServices.AI.Gemini
{
    public sealed class GeminiGateway(GenerativeModel model) : ILLMGateway
    {
        public async Task<string> GenerateResponseAsync(GenerateContentRequest request)
        {
            GeminiGenerationOptions options = request.BuildOptions();

            GenerateContentResponse response = await new Client(apiKey: model.ApiKey).Models.GenerateContentAsync(
                model: model.LLMModel,
                contents: options.Contents,
                config: options.ContentConfiguration
            );

            return GetAndValidateResponseText(response);
        }

        public async Task<string> GenerateTitleAsync(string userMessage)
        {
            GenerateContentRequest request = new()
            {
                UserMessage = userMessage,
                MaxOutputTokens = 100,
                Persona = AssistantPersona.CreateSystemPersona("Summarize the following messages into a concise title (maximum 5 words). Do not use quotes or punctuation. Use the message language in the title."),
                Temperature = 0
            };

            return await GenerateResponseAsync(request);
        }

        private static string GetAndValidateResponseText(GenerateContentResponse response)
        {
            var firstCandidate = response?.Candidates?.FirstOrDefault();

            // ... validação de null ...

            // O PULO DO GATO: Aceite STOP ou MAX_TOKENS
            // MAX_TOKENS não é erro de segurança, é limite de recurso.
            bool isSuccess = firstCandidate.FinishReason == FinishReason.STOP ||
                             firstCandidate.FinishReason == FinishReason.MAX_TOKENS;

            if (!isSuccess)
            {
                // ... lógica de exceção de Safety ...
                throw new InvalidAssistantResponseException<GeminiGateway>("...");
            }

            // Se foi MAX_TOKENS, o texto estará aqui, mas incompleto.
            var text = firstCandidate.Content?.Parts?.FirstOrDefault()?.Text;

            if (string.IsNullOrWhiteSpace(text))
                throw new InvalidAssistantResponseException<GeminiGateway>("Empty content.");

            return text;
        }
    }
}
