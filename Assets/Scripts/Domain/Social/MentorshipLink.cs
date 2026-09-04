using System;

namespace Game.Domain.Social
{
    public readonly struct MentorshipTransferResult
    {
        public float MentorPowerAfter { get; }
        public float StudentPowerAfter { get; }
        public float PercentApplied { get; }

        public MentorshipTransferResult(float mentorPowerAfter, float studentPowerAfter, float percentApplied)
        {
            MentorPowerAfter = mentorPowerAfter;
            StudentPowerAfter = studentPowerAfter;
            PercentApplied = percentApplied;
        }
    }

    /// <summary>Power-transfer mechanic gated by Bond level. Example from the design doc:
    /// mentor 100 000 power transfers 30% -> mentor 70 000; student (20 000) gains 30% of
    /// their OWN power -> 26 000. No UI required for the MVP, but the domain model exists.</summary>
    public sealed class MentorshipLink
    {
        public Bond Bond { get; }

        public MentorshipLink(Bond bond)
        {
            Bond = bond;
        }

        public MentorshipTransferResult Transfer(float mentorPower, float studentPower, float requestedPercent)
        {
            var percent = Math.Min(requestedPercent, Bond.MaxTransferPercent);
            var mentorAfter = mentorPower - mentorPower * percent;
            var studentAfter = studentPower + studentPower * percent;
            return new MentorshipTransferResult(mentorAfter, studentAfter, percent);
        }
    }
}
