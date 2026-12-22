namespace Khelvo.Core
{
    /// <summary>Gives random numbers. Tests can swap in a fixed list of numbers.</summary>
    public interface IRandomSource
    {
        /// <summary>Returns a whole number from 0 up to, but not including, <paramref name="maxExclusive"/>.</summary>
        int Next(int maxExclusive);
    }
}
