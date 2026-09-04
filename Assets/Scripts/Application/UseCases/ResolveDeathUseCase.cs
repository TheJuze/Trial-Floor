using Game.Domain.Profile;
using Game.Domain.Progression;
using Game.Domain.Runs;

namespace Game.Application.UseCases
{
    /// <summary>Ends a run on party wipe, applies the loss/conversion formula, and credits the
    /// player's permanent progress.</summary>
    public sealed class ResolveDeathUseCase
    {
        public DeathResult Execute(RunState runState, PlayerProfile profile)
        {
            var result = ProgressionMath.ResolveDeath(runState.CurrentFloor, runState.RunResource);
            profile.AddPermanentCurrency(result.RunResourceConvertedToPermanent);
            runState.EndRun();
            return result;
        }
    }
}
