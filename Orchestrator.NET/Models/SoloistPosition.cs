using System.Text.Json.Serialization;

namespace Orchestrator.NET.Models
{
    public sealed class SoloistPosition
    {
        [JsonPropertyName("position_ms")]
        public required long PositionMs { get; init; }
        [JsonPropertyName("timestamp_ms")]
        public required long TimestampMs { get; init; }
        [JsonPropertyName("speed")]
        public required float Speed { get; init; }
    }
}
