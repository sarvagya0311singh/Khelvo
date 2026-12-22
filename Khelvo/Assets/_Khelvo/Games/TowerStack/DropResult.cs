namespace Khelvo.Games.TowerStack
{
    public enum DropKind
    {
        Cut,
        Perfect,
        Miss
    }

    /// <summary>What happened when a slab was dropped.</summary>
    public readonly struct DropResult
    {
        public DropResult(DropKind kind, SlideAxis axis, Slab placed, Slab fallen, int side, double speed)
        {
            Kind = kind;
            Axis = axis;
            Placed = placed;
            Fallen = fallen;
            Side = side;
            Speed = speed;
        }

        public DropKind Kind { get; }
        public SlideAxis Axis { get; }

        /// <summary>The slab that is now on top. Not used for a miss.</summary>
        public Slab Placed { get; }

        /// <summary>The part that falls: the cut piece, or the whole slab after a miss.</summary>
        public Slab Fallen { get; }

        /// <summary>1 or -1. For a cut, the side that hangs over. For a miss, the direction of travel.</summary>
        public int Side { get; }

        /// <summary>How fast the slab was sliding.</summary>
        public double Speed { get; }
    }
}
