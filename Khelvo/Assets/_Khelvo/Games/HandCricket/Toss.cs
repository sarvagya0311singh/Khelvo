using Khelvo.Core;

namespace Khelvo.Games.HandCricket
{
    /// <summary>The toss. The CPU's number is fixed when the toss is created, before the player picks.</summary>
    public sealed class Toss
    {
        private readonly IRandomSource random;

        public Toss(IRandomSource random)
        {
            this.random = random;
            CpuNumber = random.Next(HandCricketMatch.HighestPick) + 1;
        }

        public int CpuNumber { get; }

        public bool DoesPlayerWin(bool playerCalledOdd, int playerNumber) =>
            (playerNumber + CpuNumber) % 2 == 1 == playerCalledOdd;

        /// <summary>When the CPU wins the toss, it chooses at random.</summary>
        public Side ChooseFirstBatterForCpu() => random.Next(2) == 0 ? Side.Cpu : Side.Player;
    }
}
