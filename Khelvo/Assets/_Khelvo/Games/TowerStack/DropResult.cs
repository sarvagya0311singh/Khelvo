namespace Khelvo.Games.TowerStack
{
    public enum DropKind
    {
        Cut,
        Perfect,
        Miss
    }

    /// <summary>What happened when a block was dropped.</summary>
    public readonly struct DropResult
    {
        public DropResult(DropKind kind, TowerBlock placed, TowerBlock fallen)
        {
            Kind = kind;
            Placed = placed;
            Fallen = fallen;
        }

        public DropKind Kind { get; }

        /// <summary>The block that is now on top. Not used for a miss.</summary>
        public TowerBlock Placed { get; }

        /// <summary>The part that falls away. It has no width after a perfect drop.</summary>
        public TowerBlock Fallen { get; }
    }
}
