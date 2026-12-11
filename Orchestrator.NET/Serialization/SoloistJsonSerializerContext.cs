using Orchestrator.NET.Models;
using Orchestrator.NET.Models.Actions;
using Orchestrator.NET.Models.Bases;
using System.Text.Json.Serialization;

namespace Orchestrator.NET.Serialization
{
    [JsonSourceGenerationOptions(
        GenerationMode = JsonSourceGenerationMode.Metadata,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        AllowOutOfOrderMetadataProperties = true,
        Converters = new[] { typeof(SoloistDecorationsConverter), typeof(SoloistAvailableActionsConverter) })]
    [JsonSerializable(typeof(SoloistCommandBase))]
    [JsonSerializable(typeof(SoloistEventBase))]
    [JsonSerializable(typeof(SoloistIdentity))]
    [JsonSerializable(typeof(SoloistVisualIdentity))]
    [JsonSerializable(typeof(SoloistParent))]
    [JsonSerializable(typeof(SoloistCreators))]
    [JsonSerializable(typeof(SoloistPlayback))]
    [JsonSerializable(typeof(SoloistPauseAction))]
    [JsonSerializable(typeof(SoloistPlayAction))]
    [JsonSerializable(typeof(SoloistSeekAction))]
    [JsonSerializable(typeof(SoloistSeekForwardAction))]
    [JsonSerializable(typeof(SoloistSeekBackwardAction))]
    [JsonSerializable(typeof(SoloistSkipNextAction))]
    [JsonSerializable(typeof(SoloistSkipPrevAction))]
    [JsonSerializable(typeof(SoloistAddToQueueAction))]
    [JsonSerializable(typeof(SoloistShuffleAction))]
    [JsonSerializable(typeof(SoloistSetRepeatAction))]
    public partial class SoloistJsonSerializerContext : JsonSerializerContext
    {
    }
}
