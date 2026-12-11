using Orchestrator.NET.Models.Events;
using Orchestrator.NET.Models.Events.PlaybackUpdates;
using System.Text.Json.Serialization;

namespace Orchestrator.NET.Models.Bases
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
    [JsonDerivedType(typeof(SoloistAuthState), "auth_state")]
    [JsonDerivedType(typeof(SoloistPlaybackState), "playback_state")]
    [JsonDerivedType(typeof(SoloistTrackChanged), "track_changed")]
    [JsonDerivedType(typeof(SoloistPlaybackChanged), "playback_changed")]
    [JsonDerivedType(typeof(SoloistVolumeChanged), "volume_changed")]
    [JsonDerivedType(typeof(SoloistDeviceChanged), "device_changed")]
    [JsonDerivedType(typeof(SoloistContextChanged), "context_changed")]
    [JsonDerivedType(typeof(SoloistOptionsChanged), "options_changed")]
    [JsonDerivedType(typeof(SoloistPositionSync), "position_sync")]
    [JsonDerivedType(typeof(SoloistQueueChanged), "queue_changed")]
    [JsonDerivedType(typeof(SoloistCommandResult), "command_result")]
    [JsonDerivedType(typeof(SoloistError), "error")]
    public abstract class SoloistEventBase
    {

    }
}
