using System.Collections.Generic;
using Game.Domain.Common;
using Game.Domain.Party;

namespace Game.Domain.Runs
{
    /// <summary>The single mutable "current run" aggregate. One RunState exists per active
    /// idle-run-to-death. Application use cases mutate it; Presentation only reads it.</summary>
    public sealed class RunState
    {
        public Party Party { get; }
        public int CurrentFloor { get; private set; } = 1;
        public float RunResource { get; private set; }
        public bool IsActive { get; private set; } = true;

        private readonly List<ContentId> _activeTrialModifiers = new List<ContentId>();
        public IReadOnlyList<ContentId> ActiveTrialScrollIds => _activeTrialModifiers;

        public RunState(Party party)
        {
            Party = party;
        }

        public void AdvanceFloor() => CurrentFloor++;

        public void AddRunResource(float amount) => RunResource += amount;

        public void ApplyTrialScroll(ContentId scrollId) => _activeTrialModifiers.Add(scrollId);

        public void EndRun() => IsActive = false;
    }
}
