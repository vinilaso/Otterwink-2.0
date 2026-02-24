namespace Otterwink.WebApp
{
    public record CorsPolicy(string Name, string Origins, string[] AllowedHeaders, string[] AllowedMethods)
    {
        public static List<CorsPolicy> AddedPolicies { get; } = [];

        public static readonly CorsPolicy AllowReactApp = new("AllowReactApp", "http://localhost:5173", [], []);
    }
}
