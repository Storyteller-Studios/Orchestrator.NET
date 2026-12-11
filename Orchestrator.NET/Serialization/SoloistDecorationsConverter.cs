using Orchestrator.NET.Models;
using Orchestrator.NET.Models.Primitives;

namespace Orchestrator.NET.Serialization
{
    internal sealed class SoloistDecorationsConverter : TypedDictionaryConverter<ISoloistDecoration>
    {
        public SoloistDecorationsConverter()
            : base(
                ("identity", typeof(SoloistIdentity)),
                ("visual_identity", typeof(SoloistVisualIdentity)),
                ("parent", typeof(SoloistParent)),
                ("creators", typeof(SoloistCreators)),
                ("playback", typeof(SoloistPlayback)))
        {
        }
    }
}
