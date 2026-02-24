using Otterwink.Domain.Interfaces.AI.Enums;

namespace Otterwink.Domain.Interfaces.AI.Generation
{
    public record ChatContextMessage(ChatContextMessageRole Role, string Content);
}
