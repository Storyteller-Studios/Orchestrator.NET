using Orchestrator.NET.Models.Commands;
using System.Text.Json.Serialization;

namespace Orchestrator.NET.Models.Bases
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "command")]
    [JsonDerivedType(typeof(SoloistGetAuthStateCommand), "get_auth_state")]
    [JsonDerivedType(typeof(SoloistGetStateCommand), "get_state")]
    [JsonDerivedType(typeof(SoloistGetQueueCommand), "get_queue")]
    [JsonDerivedType(typeof(SoloistSkipPrevCommand), "skip_prev")]
    [JsonDerivedType(typeof(SoloistSetRepeatContextCommand), "set_repeat_context")]
    [JsonDerivedType(typeof(SoloistSetRepeatTrackCommand), "set_repeat_track")]
    [JsonDerivedType(typeof(SoloistAddToQueueCommand), "add_to_queue")]
    [JsonDerivedType(typeof(SoloistActivateCommand), "activate")]
    [JsonDerivedType(typeof(SoloistDeactivateCommand), "deactivate")]
    [JsonDerivedType(typeof(SoloistPlayCommand), "play")]
    [JsonDerivedType(typeof(SoloistPauseCommand), "pause")]
    [JsonDerivedType(typeof(SoloistSkipNextCommand), "skip_next")]
    [JsonDerivedType(typeof(SoloistSeekCommand), "seek")]
    [JsonDerivedType(typeof(SoloistSetVolumeCommand), "set_volume")]
    [JsonDerivedType(typeof(SoloistSetShuffleCommand), "set_shuffle")]
    public abstract class SoloistCommandBase
    {
        [JsonPropertyName("type")]
        public string Type => "command";
    }
}
