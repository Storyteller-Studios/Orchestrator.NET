using System.Text.Json.Serialization;
using Orchestrator.NET.Models.Primitives;

namespace Orchestrator.NET.Models
{
    public sealed class SoloistEntity
    {
        [JsonPropertyName("uri")]
        public string? Uri { get; init; }

        [JsonPropertyName("entity_type")]
        public required string EntityType { get; init; }
        [JsonPropertyName("decorations")]
        public required TypedDictionary<ISoloistDecoration> Decorations { get; init; }
    }
}
