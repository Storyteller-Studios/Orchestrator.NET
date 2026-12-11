using Orchestrator.NET.Models.Bases;
using System.Text.Json.Serialization;

namespace Orchestrator.NET.Models.Events
{
    public sealed class SoloistAuthState : SoloistEventBase
    {
        [JsonPropertyName("logged_in")]
        public required bool LoggedIn { get; init; }
        [JsonPropertyName("is_active")]
        public required bool IsActive { get; init; }
        [JsonPropertyName("device_name")]
        public required string DeviceName { get; init; }
    }
}
