namespace Game.Domain.Sect
{
    /// <summary>One member's contribution ledger within a Sect. AvailableMerit is what they
    /// can currently spend on upgrades; LifetimeContribution never decreases (used for the
    /// Legacy Bonus on leaving, see Sect.CalculateLegacyBonus).</summary>
    public sealed class SectContribution
    {
        public string PlayerId { get; }
        public float LifetimeContribution { get; private set; }
        public float AvailableMerit { get; private set; }

        public SectContribution(string playerId)
        {
            PlayerId = playerId;
        }

        public void Add(float amount)
        {
            LifetimeContribution += amount;
            AvailableMerit += amount;
        }

        public bool TrySpend(float amount)
        {
            if (AvailableMerit < amount) return false;
            AvailableMerit -= amount;
            return true;
        }
    }
}
