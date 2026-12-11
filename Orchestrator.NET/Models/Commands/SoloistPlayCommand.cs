using Orchestrator.NET.Models.Bases;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Orchestrator.NET.Models.Commands
{
    public sealed class SoloistPlayCommand : SoloistCommandBase
    {
        [JsonPropertyName("uri")]
        public string? Uri { get; set; }
    }
}
