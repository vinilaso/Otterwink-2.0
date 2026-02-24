namespace Otterwink.Domain.Interfaces.AI.Generation
{
    public record GenerateContentRequest
    {
        /// <summary>
        /// Mensagem do usuário para o assistente.
        /// </summary>
        public required string UserMessage { get; init; }

        /// <summary>
        /// Persona (personalidade) que o LLM deverá assumir. Se for <see langword="null"/>, assumirá a personalidade padrão de seu modelo.
        /// </summary>
        public AssistantPersona? Persona { get; init; }

        /// <summary>
        /// Histórico de mensagens enviadas anteriormente à mensagem atual. São utilizadas para a criação de um contexto para o LLM.
        /// </summary>
        public IEnumerable<ChatContextMessage> History { get; init; } = [];

        /// <summary>
        /// Define o nível de alucinação do modelo. Quanto mais alto, maior o nível de alucinação. Quando <see langword="null"/>, utiliza o nível padrão (~0.7).
        /// </summary>
        public double? Temperature { get; init; }

        /// <summary>
        /// Define o máximo de tokens que podem ser consumidos pelo LLM para a geração da resposta.
        /// </summary>
        public required int MaxOutputTokens { get; init; }

    }
}
