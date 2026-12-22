using System;

namespace Khelvo.Core
{
    /// <summary>The normal random numbers used while playing.</summary>
    public sealed class SystemRandomSource : IRandomSource
    {
        private readonly Random random = new Random();

        public int Next(int maxExclusive) => random.Next(maxExclusive);
    }
}
