using System.Collections.Generic;
using Game.Domain.Common;

namespace Game.Domain.Trials
{
    public sealed class TrialScroll
    {
        public ContentId Id { get; }
        public IReadOnlyList<TrialModifier> Modifiers { get; }

        public TrialScroll(ContentId id, IReadOnlyList<TrialModifier> modifiers)
        {
            Id = id;
            Modifiers = modifiers;
        }
    }
}
