using Orchestrator.NET.Models.Actions;
using Orchestrator.NET.Models.Bases;
using Orchestrator.NET.Models.Primitives;

namespace Orchestrator.NET.Serialization
{
    internal sealed class SoloistAvailableActionsConverter : TypedDictionaryConverter<SoloistActionBase>
    {
        public SoloistAvailableActionsConverter()
            : base(
                ("pause", typeof(SoloistPauseAction)),
                ("play", typeof(SoloistPlayAction)),
                ("seek", typeof(SoloistSeekAction)),
                ("seek_forward", typeof(SoloistSeekForwardAction)),
                ("seek_backward", typeof(SoloistSeekBackwardAction)),
                ("skip_next", typeof(SoloistSkipNextAction)),
                ("skip_prev", typeof(SoloistSkipPrevAction)),
                ("add_to_queue", typeof(SoloistAddToQueueAction)),
                ("shuffle", typeof(SoloistShuffleAction)),
                ("set_repeat", typeof(SoloistSetRepeatAction)))
        {
        }
    }
}
