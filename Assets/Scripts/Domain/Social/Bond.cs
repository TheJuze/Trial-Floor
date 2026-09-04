using System;

namespace Game.Domain.Social
{
    /// <summary>Relationship strength between two players. Caps how much power can be
    /// transferred via MentorshipLink. Formula is a placeholder - tune during content design,
    /// the important part is that domain logic already routes through it.</summary>
    public sealed class Bond
    {
        public string PlayerAId { get; }
        public string PlayerBId { get; }
        public int Level { get; private set; }

        public Bond(string playerAId, string playerBId, int level = 0)
        {
            PlayerAId = playerAId;
            PlayerBId = playerBId;
            Level = level;
        }

        public void IncreaseLevel() => Level++;

        public float MaxTransferPercent => Math.Min(0.30f, 0.05f + Level * 0.05f);
    }
}
