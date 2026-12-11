using Orchestrator.NET.Models.Bases;
using System.Text.Json.Serialization;

namespace Orchestrator.NET.Models.Events.PlaybackUpdates
{
    public sealed class SoloistOptionsChanged : SoloistEventBase
    {
        [JsonPropertyName("options")]
        public required SoloistOptions Options { get; init; }
    }
}
