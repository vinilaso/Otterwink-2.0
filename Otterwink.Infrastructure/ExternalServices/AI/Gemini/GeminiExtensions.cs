using Google.GenAI.Types;
using Otterwink.Domain.Interfaces.AI.Enums;
using Otterwink.Domain.Interfaces.AI.Generation;

namespace Otterwink.Infrastructure.ExternalServices.AI.Gemini
{
    internal static class GeminiExtensions
    {
        internal static GeminiGenerationOptions BuildOptions(this GenerateContentRequest request)
        {
            return new GeminiGenerationOptions(request.BuildContents(), request.BuildContentConfig());
        }

        private static GenerateContentConfig BuildContentConfig(this GenerateContentRequest request)
        {
            if (request is null)
                return new() { MaxOutputTokens = MaxOutputTokens.SmallResponses };

            return new()
            {
                SystemInstruction = request.BuildSystemInstructionContent(),
                //MaxOutputTokens = request.GetNormalizedMaxOutputTokens(),
                Temperature = request.Temperature,
            };
        }

        private static Content? BuildSystemInstructionContent(this GenerateContentRequest request)
        {
            if (request?.Persona is null) return null;

            Part personaPart = new() { Text = request.Persona.Prompt };

            return new Content
            {
                Role = GeminiContentRoles.User,
                Parts = [personaPart]
            };
        }

        private static List<Content> BuildContents(this GenerateContentRequest request)
        {
            if (request is null) return [];

            List<Content> contents = [];

            if (request.History is not null)
            {
                foreach (ChatContextMessage contextMessage in request.History)
                {
                    if (contextMessage is null) continue;

                    contents.Add(new Content
                    {
                        Role = contextMessage.Role == ChatContextMessageRole.User ? GeminiContentRoles.User : GeminiContentRoles.Model,
                        Parts = [new() { Text = contextMessage.Content }]
                    });
                }
            }

            contents.Add(new Content
            {
                Role = GeminiContentRoles.User,
                Parts = [new() { Text = request.UserMessage }]
            });

            return contents;
        }

        private static int GetNormalizedMaxOutputTokens(this GenerateContentRequest request)
        {
            if (request is null) return MaxOutputTokens.SmallResponses;
            return Math.Min(request.MaxOutputTokens, MaxOutputTokens.LargeResponses);
        }
    }
}
