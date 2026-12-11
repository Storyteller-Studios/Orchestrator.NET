using Orchestrator.NET.Models.Bases;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Orchestrator.NET.Models.Events
{
    public sealed class SoloistPositionSync : SoloistEventBase
    {
        [JsonPropertyName("position")]
        public required SoloistPosition Position { get; init; }
    }
}
