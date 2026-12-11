using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Orchestrator.NET.Models
{
    public sealed class SoloistCreators : List<SoloistCreator>, ISoloistDecoration
    {
    }

    public sealed class SoloistCreator
    {
        [JsonPropertyName("entity")]
        public required SoloistEntity Entity { get; init; }
    }
}
