using System.Collections.Generic;
using Khelvo.Core;

namespace Khelvo.Tests
{
    /// <summary>Gives the listed numbers in order, then keeps giving 1 (or 0 when only 0 is allowed).</summary>
    public sealed class FixedRandom : IRandomSource
    {
        private readonly Queue<int> numbers;

        public FixedRandom(params int[] numbers) => this.numbers = new Queue<int>(numbers);

        public int Calls { get; private set; }

        public int Next(int maxExclusive)
        {
            Calls++;
            int number = numbers.Count > 0 ? numbers.Dequeue() : 1;
            return number < maxExclusive ? number : maxExclusive - 1;
        }
    }
}
