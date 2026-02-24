namespace Otterwink.Domain.Interfaces.AI.Generation
{
    public record AssistantPersona
    {
        private static readonly List<AssistantPersona> _defaultPesonas = [];
        public static IReadOnlyList<AssistantPersona> DefaultPersonas => _defaultPesonas.AsReadOnly();

        public required string Prompt { get; init; }

        private AssistantPersona() { }

        public static readonly AssistantPersona BaseAssistant = new() { Prompt = "You are a personal assistant. Your task is to answer all the messages that you receive in a friendly tone, and you should always suggest more subjects related to the main subject when the conversation is about to end. In your answers, you should use the language of the received message." };
        public static readonly AssistantPersona Developer = new() { Prompt = "...." };

        static AssistantPersona()
        {
            _defaultPesonas.Add(BaseAssistant);
            _defaultPesonas.Add(Developer);
        }

        public static AssistantPersona CreateSystemPersona(string prompt)
        {
            return new AssistantPersona() { Prompt =  prompt };
        }
    }
}
