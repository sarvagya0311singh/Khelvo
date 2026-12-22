namespace Khelvo.Games.DotsAndBoxes
{
    /// <summary>The order is saved, so do not change it.</summary>
    public enum BoardSize
    {
        Small,
        Normal,
        Large
    }

    public static class BoardSizeExtensions
    {
        /// <summary>How many boxes fit along one side: 3, 4 or 5.</summary>
        public static int BoxesPerSide(this BoardSize size) => (int)size + 3;
    }
}
