using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Orchestrator.NET.Models
{
    public sealed class SoloistVisualIdentity : ISoloistDecoration
    {
        [JsonPropertyName("cover")]
        public List<SoloistCover>? Cover { get; init; }
    }
}
