using Orchestrator.NET.Models.Bases;
using System.Text.Json.Serialization;

namespace Orchestrator.NET.Models.Commands
{
    public sealed class SoloistAddToQueueCommand : SoloistCommandBase
    {
        [JsonPropertyName("uri")]
        public required string Uri { get; set; }
    }
}
