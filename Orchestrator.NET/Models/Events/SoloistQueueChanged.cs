using Orchestrator.NET.Models.Bases;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Orchestrator.NET.Models.Events
{
    public sealed class SoloistQueueChanged : SoloistEventBase
    {
        [JsonPropertyName("previous")]
        public required List<SoloistQueueItem> Previous { get; init; }
        [JsonPropertyName("upcoming")]
        public required List<SoloistQueueItem> Upcoming { get; init; }
    }
}
