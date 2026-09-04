using Game.Domain.Common;

namespace Game.Domain.Characters
{
    /// <summary>
    /// Static definition of one ability a character can use. Whether it currently fires
    /// automatically is tracked separately (see AutomationRule) - an ability itself doesn't
    /// know if a talent has automated it.
    /// </summary>
    public sealed class Ability
    {
        public ContentId Id { get; }
        public float CooldownSeconds { get; }
        public float Power { get; }

        public Ability(ContentId id, float cooldownSeconds, float power)
        {
            Id = id;
            CooldownSeconds = cooldownSeconds;
            Power = power;
        }
    }
}
