namespace Khelvo.Games.TowerStack
{
    /// <summary>
    /// Measures how long the block has been moving, from real times. It does not count frames, so a
    /// slow phone and a fast phone always agree.
    /// </summary>
    public sealed class BlockClock
    {
        private double startTime;
        private double frozenSeconds;

        public bool IsRunning { get; private set; }

        public void Reset()
        {
            IsRunning = false;
            frozenSeconds = 0;
        }

        /// <summary>Starts, or carries on from where it stopped.</summary>
        public void Run(double now)
        {
            startTime = now - frozenSeconds;
            IsRunning = true;
        }

        public void Stop(double now)
        {
            if (IsRunning)
            {
                frozenSeconds = SecondsAt(now);
                IsRunning = false;
            }
        }

        /// <summary>How long the block had been moving at the given moment. Never less than 0.</summary>
        public double SecondsAt(double time)
        {
            double seconds = IsRunning ? time - startTime : frozenSeconds;
            return seconds > 0 ? seconds : 0;
        }
    }
}
