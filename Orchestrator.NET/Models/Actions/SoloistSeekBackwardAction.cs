using Orchestrator.NET.Models.Bases;
using System.Text.Json.Serialization;

namespace Orchestrator.NET.Models.Actions
{
    public sealed class SoloistSeekBackwardAction : SoloistActionBase
    {
        [JsonPropertyName("step_ms")]
        public long? StepMs { get; init; }
    }
}
