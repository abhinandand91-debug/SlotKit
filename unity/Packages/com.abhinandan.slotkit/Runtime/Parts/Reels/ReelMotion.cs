using System;

namespace SlotKit
{
    /// <summary>
    /// The movement of one reel: it speeds up, turns at full speed and lands with a small bounce.
    /// It only counts rows and knows nothing about graphics, so it is easy to test.
    /// </summary>
    public sealed class ReelMotion
    {
        private const float SpeedUpTime = 0.2f;
        private const float LandingTime = 0.4f;

        // How far the reel goes past its stop before it settles. 1.7 is the usual value for this kind of bounce.
        private const float Bounce = 1.70158f;

        // The landing curve starts this many times faster than its average, so the speed does not jump
        private const float LandingStartSpeed = 3f + Bounce;

        private readonly float rowsPerSecond;
        private float time;
        private float fullSpeedTime;

        public ReelMotion(float rowsPerSecond)
        {
            this.rowsPerSecond = rowsPerSecond;
        }

        public bool IsMoving { get; private set; }

        /// <summary>How many rows this whole spin moves.</summary>
        public int RowsInSpin { get; private set; }

        /// <summary>How many rows are left. It is 0 at the end, and a little below 0 during the bounce.</summary>
        public float RowsLeft { get; private set; }

        private float SpeedUpRows
        {
            get
            {
                return rowsPerSecond * SpeedUpTime / 2f;
            }
        }

        private float LandingRows
        {
            get
            {
                return rowsPerSecond * LandingTime / LandingStartSpeed;
            }
        }

        public void Start(float secondsAtFullSpeed)
        {
            // The reel must end exactly on a row, so the number of rows is rounded up and the time follows from it
            float wantedRows = SpeedUpRows + rowsPerSecond * secondsAtFullSpeed + LandingRows;
            RowsInSpin = (int)Math.Ceiling(wantedRows);
            fullSpeedTime = (RowsInSpin - SpeedUpRows - LandingRows) / rowsPerSecond;
            RowsLeft = RowsInSpin;
            time = 0f;
            IsMoving = true;
        }

        public void Advance(float seconds)
        {
            time += seconds;
            float landingStart = SpeedUpTime + fullSpeedTime;
            if (time >= landingStart + LandingTime)
            {
                RowsLeft = 0f;
                IsMoving = false;
            }
            else if (time >= landingStart)
            {
                RowsLeft = LandingRows * RowsLeftInLanding((time - landingStart) / LandingTime);
            }
            else if (time >= SpeedUpTime)
            {
                RowsLeft = RowsInSpin - SpeedUpRows - rowsPerSecond * (time - SpeedUpTime);
            }
            else
            {
                RowsLeft = RowsInSpin - SpeedUpRows * (time / SpeedUpTime) * (time / SpeedUpTime);
            }
        }

        // Goes from 1 to 0, but dips below 0 on the way. Animators call this curve "ease out back".
        private static float RowsLeftInLanding(float progress)
        {
            float remaining = 1f - progress;
            return remaining * remaining * ((Bounce + 1f) * remaining - Bounce);
        }
    }
}
