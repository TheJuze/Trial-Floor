using Game.Domain.Common;

namespace Game.Domain.Characters
{
    /// <summary>
    /// Generic combat role a class fills. Automation/NPC/UI logic can branch on this without
    /// knowing about specific classes, so new classes (or a theme pack's renamed ones) don't
    /// require touching mechanics code.
    /// </summary>
    public enum CombatRole
    {
        Damage,
        Tank,
        Healer,
        Support
    }

    /// <summary>
    /// Identity of a character class. The numeric/behavioural payload (base stats, ability ids,
    /// base-building bonus) lives in Content.CharacterClassDefinition (ScriptableObject) and is
    /// converted into this + CharacterStats/Ability at load time. Domain never references the
    /// ScriptableObject directly.
    /// </summary>
    public sealed class CharacterClass
    {
        public ContentId Id { get; }
        public CombatRole Role { get; }

        public CharacterClass(ContentId id, CombatRole role)
        {
            Id = id;
            Role = role;
        }
    }
}
