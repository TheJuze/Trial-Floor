using System;
using Game.Domain.Common;

namespace Game.Domain.Characters
{
    /// <summary>Runtime cooldown tracker for one ability instance on one character.</summary>
    public sealed class AbilityCooldown
    {
        public ContentId AbilityId { get; }
        public float RemainingSeconds { get; private set; }
        public bool IsReady => RemainingSeconds <= 0f;

        public AbilityCooldown(ContentId abilityId)
        {
            AbilityId = abilityId;
        }

        public void Tick(float deltaSeconds)
        {
            if (RemainingSeconds > 0f)
                RemainingSeconds = Math.Max(0f, RemainingSeconds - deltaSeconds);
        }

        public void Trigger(float cooldownSeconds)
        {
            RemainingSeconds = cooldownSeconds;
        }
    }
}
