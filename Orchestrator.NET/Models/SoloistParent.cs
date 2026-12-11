using System.Text.Json.Serialization;

namespace Orchestrator.NET.Models
{
    public sealed class SoloistParent : ISoloistDecoration
    {
        [JsonPropertyName("entity")]
        public required SoloistEntity Entity { get; init; }
    }
}
