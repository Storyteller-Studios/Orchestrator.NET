using Orchestrator.NET.Models.Bases;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Orchestrator.NET.Models.Events.PlaybackUpdates
{
    public sealed class SoloistVolumeChanged : SoloistEventBase
    {
        [JsonPropertyName("volume")]
        public required int Volume { get; init; }
    }
}
