using NUnit.Framework;
using Game.Domain.Progression;

namespace Game.Domain.Tests
{
    public class ProgressionMathTests
    {
        [Test]
        public void ResolveDeath_Loses30PercentOfRunResourceByDefault()
        {
            var result = ProgressionMath.ResolveDeath(floorReached: 12, runResource: 1000f);
            Assert.AreEqual(300f, result.RunResourceLost, 0.001f);
            Assert.AreEqual(700f, result.RunResourceConvertedToPermanent, 0.001f);
        }

        [Test]
        public void NpcEfficiency_StartsAt60PercentAndCapsAt80Percent()
        {
            Assert.AreEqual(0.60f, ProgressionMath.NpcEfficiencyAtUpgradeLevel(0), 0.001f);
            Assert.AreEqual(0.80f, ProgressionMath.NpcEfficiencyAtUpgradeLevel(100), 0.001f);
        }
    }
}
