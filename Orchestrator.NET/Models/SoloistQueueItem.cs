using System.Text.Json.Serialization;

namespace Orchestrator.NET.Models
{
    public sealed class SoloistQueueItem
    {
        [JsonPropertyName("uid")]
        public required string Uid { get; init; }
        [JsonPropertyName("source")]
        public required string Source { get; init; }
        [JsonPropertyName("item")]
        public required SoloistEntity Item { get; init; }
    }
}
