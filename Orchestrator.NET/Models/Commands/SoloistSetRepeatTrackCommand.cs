using Orchestrator.NET.Models.Bases;
using System.Text.Json.Serialization;

namespace Orchestrator.NET.Models.Commands
{
    public sealed class SoloistSetRepeatTrackCommand : SoloistCommandBase
    {
        [JsonPropertyName("enabled")]
        public required bool Enabled { get; set; }
    }
}
