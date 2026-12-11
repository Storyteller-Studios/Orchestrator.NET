using Orchestrator.NET.Models.Bases;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Orchestrator.NET.Models.Commands
{
    public sealed class SoloistSeekCommand : SoloistCommandBase
    {
        [JsonPropertyName("position_ms")]
        public long PositionMs { get; set; }
    }
}
