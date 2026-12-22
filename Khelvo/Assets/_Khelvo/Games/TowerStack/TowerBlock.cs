namespace Khelvo.Games.TowerStack
{
    /// <summary>A block's place from side to side. 0 is the middle of the play area.</summary>
    public readonly struct TowerBlock
    {
        public TowerBlock(double center, double width)
        {
            Center = center;
            Width = width;
        }

        public double Center { get; }
        public double Width { get; }
        public double Left => Center - Width / 2;
        public double Right => Center + Width / 2;

        public static TowerBlock FromEdges(double left, double right) =>
            new TowerBlock((left + right) / 2, right - left);
    }
}
