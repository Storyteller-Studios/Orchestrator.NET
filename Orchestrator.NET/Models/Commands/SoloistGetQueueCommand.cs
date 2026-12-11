using Orchestrator.NET.Models.Bases;
using System.Text.Json.Serialization;

namespace Orchestrator.NET.Models.Commands
{
    public sealed class SoloistGetQueueCommand : SoloistCommandBase
    {
        [JsonPropertyName("limit")]
        public int? Limit { get; set; }
    }
}
