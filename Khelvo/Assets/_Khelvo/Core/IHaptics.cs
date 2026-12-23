namespace Khelvo.Core
{
    public interface IHaptics
    {
        /// <summary>A short, light buzz.</summary>
        void Tap();

        /// <summary>A stronger buzz, for something big such as losing.</summary>
        void Strong();
    }
}
