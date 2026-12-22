using System;
using Khelvo.Core;

namespace Khelvo.Tests
{
    /// <summary>Random numbers that come out the same every time for the same seed.</summary>
    public sealed class SeededRandom : IRandomSource
    {
        private readonly Random random;

        public SeededRandom(int seed) => random = new Random(seed);

        public int Next(int maxExclusive) => random.Next(maxExclusive);
    }
}
