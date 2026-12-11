using System.Text.Json.Serialization;
using System.Collections.Generic;

namespace Orchestrator.NET.Models
{
    public sealed class SoloistOptions
    {
        [JsonPropertyName("shuffle")]
        public required bool Shuffle { get; init; }
        [JsonPropertyName("repeat")]
        public required string Repeat { get; init; }
        [JsonPropertyName("playback_speed")]
        public required float PlaybackSpeed { get; init; }
        [JsonPropertyName("modes")]
        public required Dictionary<string, string> Modes { get; init; }
    }
}
