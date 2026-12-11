using Orchestrator.NET.Models.Bases;
using Orchestrator.NET.Models.Primitives;
using System.Text.Json.Serialization;

namespace Orchestrator.NET.Models
{
    public sealed class SoloistPlaybackState : SoloistEventBase
    {
        [JsonPropertyName("status")]
        public required string Status { get; init; }
        [JsonPropertyName("item")]
        public required SoloistEntity Item { get; init; }
        [JsonPropertyName("context")]
        public required SoloistEntity Context { get; init; }
        [JsonPropertyName("position")]
        public required SoloistPosition Position { get; init; }
        [JsonPropertyName("volume")]
        public required int Volume { get; init; }
        [JsonPropertyName("is_active")]
        public required bool IsActive { get; init; }
        [JsonPropertyName("options")]
        public required SoloistOptions Options { get; init; }
        [JsonPropertyName("available_actions")]
        public required TypedDictionary<SoloistActionBase> AvailableActions { get; init; }
    }
}
