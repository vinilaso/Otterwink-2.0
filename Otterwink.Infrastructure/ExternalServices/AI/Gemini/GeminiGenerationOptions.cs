using Google.GenAI.Types;

namespace Otterwink.Infrastructure.ExternalServices.AI.Gemini
{
    internal record GeminiGenerationOptions(List<Content> Contents, GenerateContentConfig ContentConfiguration);
}
