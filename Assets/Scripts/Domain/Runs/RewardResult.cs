using System.Collections.Generic;
using Game.Domain.Common;

namespace Game.Domain.Runs
{
    public sealed class RewardResult
    {
        public float PermanentCurrencyGained { get; }
        public IReadOnlyDictionary<ContentId, float> ResourceGains { get; }

        public RewardResult(float permanentCurrencyGained, IReadOnlyDictionary<ContentId, float> resourceGains)
        {
            PermanentCurrencyGained = permanentCurrencyGained;
            ResourceGains = resourceGains;
        }
    }
}
