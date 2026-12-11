using Orchestrator.NET.Models.Bases;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Orchestrator.NET.Models.Events
{
    public sealed class SoloistError : SoloistEventBase
    {
        [JsonPropertyName("message")]
        public required string Message { get; init; }
    }
}
