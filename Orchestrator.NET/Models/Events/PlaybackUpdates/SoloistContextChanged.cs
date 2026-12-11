using Orchestrator.NET.Models.Bases;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Orchestrator.NET.Models.Events.PlaybackUpdates
{
    public sealed class SoloistContextChanged : SoloistEventBase
    {
        [JsonPropertyName("context")]
        public required SoloistEntity Context { get; init; }
    }
}
