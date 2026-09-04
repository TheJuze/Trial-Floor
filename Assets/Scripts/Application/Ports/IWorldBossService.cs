using Game.Domain.Common;
using Game.Domain.Runs;

namespace Game.Application.Ports
{
    /// <summary>
    /// Port for "who is the boss on this Trial Floor, and what's its shared HP". MVP backs
    /// this with Infrastructure.WorldBoss.LocalWorldBossService (fully local, per-run boss).
    /// Later a networked WorldBossService can implement the same port so a floor-10/20/30 boss
    /// can be a real shared-HP world event without touching Application or Presentation code.
    /// </summary>
    public interface IWorldBossService
    {
        Boss GetBossForFloor(int floorNumber);
        void ReportDamage(ContentId bossId, float damage);
    }
}
