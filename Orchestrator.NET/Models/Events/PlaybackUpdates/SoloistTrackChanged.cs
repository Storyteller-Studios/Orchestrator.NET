using Orchestrator.NET.Models.Bases;
using System.Text.Json.Serialization;

namespace Orchestrator.NET.Models.Events.PlaybackUpdates
{
    public sealed class SoloistTrackChanged : SoloistEventBase
    {
        [JsonPropertyName("item")]
        public required SoloistEntity Item { get; init; }
    }
}
