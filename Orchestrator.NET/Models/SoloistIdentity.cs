using System.Text.Json.Serialization;

namespace Orchestrator.NET.Models
{
    public sealed class SoloistIdentity : ISoloistDecoration
    {
        [JsonPropertyName("name")]
        public string? Name { get; init; }
    }
}
