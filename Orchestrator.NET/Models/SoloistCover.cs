using System.Text.Json.Serialization;

namespace Orchestrator.NET.Models
{
    public sealed class SoloistCover
    {
        [JsonPropertyName("url")]
        public required string Url { get; init; }
        [JsonPropertyName("size")]
        public required string Size { get; init; }
    }
}
