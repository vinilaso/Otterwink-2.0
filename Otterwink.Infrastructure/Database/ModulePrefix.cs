namespace Otterwink.Infrastructure.Database
{
    public sealed class ModulePrefix
    {
        public string Value { get; }

        private ModulePrefix(string value)
        {
            Value = value;
        }

        public static readonly ModulePrefix Chat = new("CHAT");
        public static readonly ModulePrefix Identity = new("IDENTITY");

        public static implicit operator string(ModulePrefix prefix) => prefix.Value;

        public override string ToString() => Value;
    }
}
