using Game.Domain.Common;

namespace Game.Domain.Trials
{
    public enum ModifierTarget
    {
        Party,
        Monster
    }

    /// <summary>One stat multiplier applied by a Trial Scroll. StatId is a ContentId
    /// ("stat_party_damage", "stat_monster_attack_speed", ...) so new stats/scrolls are pure
    /// content additions - no new C# type required.</summary>
    public sealed class TrialModifier
    {
        public ContentId StatId { get; }
        public ModifierTarget Target { get; }
        public float Multiplier { get; }

        public TrialModifier(ContentId statId, ModifierTarget target, float multiplier)
        {
            StatId = statId;
            Target = target;
            Multiplier = multiplier;
        }
    }
}
