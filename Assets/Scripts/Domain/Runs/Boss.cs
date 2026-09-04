using Game.Domain.Characters;
using Game.Domain.Common;

namespace Game.Domain.Runs
{
    /// <summary>Trial Floor boss. Separate type (not just a "big Enemy") because the future
    /// World Boss feature reuses the boss identity across many local runs - see
    /// Infrastructure.WorldBoss.IWorldBossService.</summary>
    public sealed class Boss : Enemy
    {
        public ContentId TrialFloorId { get; }

        public Boss(ContentId id, ContentId trialFloorId, CharacterStats stats) : base(id, stats)
        {
            TrialFloorId = trialFloorId;
        }
    }
}
