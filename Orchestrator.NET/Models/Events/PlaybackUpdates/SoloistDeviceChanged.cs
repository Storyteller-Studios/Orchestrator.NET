using Orchestrator.NET.Models.Bases;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Orchestrator.NET.Models.Events.PlaybackUpdates
{
    public sealed class SoloistDeviceChanged : SoloistEventBase
    {
        [JsonPropertyName("is_active")]
        public required bool IsActive { get; init; }
        [JsonPropertyName("device_name")]
        public required string DeviceName { get; init; }
    }
}
