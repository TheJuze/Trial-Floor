namespace Game.Domain.Runs
{
    /// <summary>Outcome of a party wipe - produced by Domain.Progression.ProgressionMath,
    /// consumed by Application.UseCases.ResolveDeathUseCase.</summary>
    public sealed class DeathResult
    {
        public int FloorReached { get; }
        public float RunResourceLost { get; }
        public float RunResourceConvertedToPermanent { get; }

        public DeathResult(int floorReached, float runResourceLost, float runResourceConvertedToPermanent)
        {
            FloorReached = floorReached;
            RunResourceLost = runResourceLost;
            RunResourceConvertedToPermanent = runResourceConvertedToPermanent;
        }
    }
}
