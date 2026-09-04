using Game.Domain.Common;

namespace Game.Domain.Automation
{
    public enum AutomationTrigger
    {
        HealthBelowPercent,
        BossPresent,
        AbilityOffCooldown,
        AfkState
    }

    /// <summary>Unlocked by a Talent (see Talent.UnlocksAutomation). Domain.Automation's
    /// AutomationSystem (Application-facing service, see docs/ARCHITECTURE.md) evaluates a
    /// character's active rules each tick and triggers abilities without player input.</summary>
    public sealed class AutomationRule
    {
        public ContentId AbilityId { get; }
        public AutomationTrigger Trigger { get; }
        public float Threshold { get; }

        public AutomationRule(ContentId abilityId, AutomationTrigger trigger, float threshold = 0f)
        {
            AbilityId = abilityId;
            Trigger = trigger;
            Threshold = threshold;
        }
    }
}
