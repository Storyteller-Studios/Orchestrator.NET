using Orchestrator.NET.Models.Bases;
using System.Text.Json.Serialization;

namespace Orchestrator.NET.Models.Events.PlaybackUpdates
{
    public sealed class SoloistPlaybackChanged : SoloistEventBase
    {
        [JsonPropertyName("status")]
        public required string Status { get; init; }
    }
}
