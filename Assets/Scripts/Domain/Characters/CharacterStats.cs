namespace Game.Domain.Characters
{
    /// <summary>
    /// Mutable combat stat block shared by player characters, NPC companions and enemies.
    /// Pure data + tiny helpers - all the math that reads/writes it lives in Domain.Combat.
    /// </summary>
    public sealed class CharacterStats
    {
        public float MaxHealth { get; set; }
        public float CurrentHealth { get; set; }
        public float AttackPower { get; set; }
        public float Defense { get; set; }
        public float HealPower { get; set; }
        public float AttackSpeedMultiplier { get; set; } = 1f;
        public float DamageTakenMultiplier { get; set; } = 1f;

        public bool IsAlive => CurrentHealth > 0f;

        public CharacterStats Clone() => new CharacterStats
        {
            MaxHealth = MaxHealth,
            CurrentHealth = CurrentHealth,
            AttackPower = AttackPower,
            Defense = Defense,
            HealPower = HealPower,
            AttackSpeedMultiplier = AttackSpeedMultiplier,
            DamageTakenMultiplier = DamageTakenMultiplier
        };
    }
}
