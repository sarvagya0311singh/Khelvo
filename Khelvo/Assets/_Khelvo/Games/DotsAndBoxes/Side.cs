namespace Khelvo.Games.DotsAndBoxes
{
    public enum Side
    {
        Player,
        Cpu
    }

    public static class SideExtensions
    {
        public static Side Other(this Side side) => side == Side.Player ? Side.Cpu : Side.Player;
    }
}
