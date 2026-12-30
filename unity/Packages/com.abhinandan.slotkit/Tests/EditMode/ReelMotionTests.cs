using NUnit.Framework;

namespace SlotKit.Tests
{
    public sealed class ReelMotionTests
    {
        private const float RowsPerSecond = 22f;

        [TestCase(1f / 60f)]
        [TestCase(1f / 24f)]
        [TestCase(0.5f)]
        public void TheReelAlwaysEndsExactlyOnItsStop(float frameTime)
        {
            var motion = new ReelMotion(RowsPerSecond);
            motion.Start(0.8f);
            for (int frame = 0; frame < 1000 && motion.IsMoving; frame++)
            {
                motion.Advance(frameTime);
            }

            Assert.IsFalse(motion.IsMoving);
            Assert.AreEqual(0f, motion.RowsLeft);
        }

        [Test]
        public void TheReelNeverJumps()
        {
            const float frameTime = 1f / 120f;
            var motion = new ReelMotion(RowsPerSecond);
            motion.Start(0.8f);
            float previous = motion.RowsLeft;
            float lowest = previous;
            while (motion.IsMoving)
            {
                motion.Advance(frameTime);
                Assert.Less(System.Math.Abs(previous - motion.RowsLeft), RowsPerSecond * frameTime * 1.2f);
                previous = motion.RowsLeft;
                lowest = System.Math.Min(lowest, previous);
            }

            Assert.Less(lowest, 0f, "The reel should bounce a little");
            Assert.Greater(lowest, -1f, "The bounce must stay smaller than one row");
        }
    }
}
