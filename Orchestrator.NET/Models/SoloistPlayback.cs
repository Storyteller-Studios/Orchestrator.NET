using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Orchestrator.NET.Models
{
    public sealed class SoloistPlayback : ISoloistDecoration
    {
        [JsonPropertyName("duration_ms")]
        public long? DurationMs { get; init; }

        [JsonPropertyName("content_ratings")]
        public List<string>? ContentRatings { get; init; }
    }
}
