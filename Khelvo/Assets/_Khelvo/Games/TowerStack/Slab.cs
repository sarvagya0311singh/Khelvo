namespace Khelvo.Games.TowerStack
{
    /// <summary>
    /// A slab's place and size, seen from above. Z follows the spec, which is right-handed. Only the
    /// drawing code turns it round for Unity.
    /// </summary>
    public readonly struct Slab
    {
        public Slab(double x, double z, double width, double depth)
        {
            X = x;
            Z = z;
            Width = width;
            Depth = depth;
        }

        public double X { get; }
        public double Z { get; }

        /// <summary>The size along X.</summary>
        public double Width { get; }

        /// <summary>The size along Z.</summary>
        public double Depth { get; }

        public double CenterOn(SlideAxis axis) => axis == SlideAxis.X ? X : Z;

        public double SizeOn(SlideAxis axis) => axis == SlideAxis.X ? Width : Depth;

        /// <summary>The same slab with another centre and size on one axis.</summary>
        public Slab With(SlideAxis axis, double center, double size) => axis == SlideAxis.X
            ? new Slab(center, Z, size, Depth)
            : new Slab(X, center, Width, size);

        public Slab MovedTo(SlideAxis axis, double center) => With(axis, center, SizeOn(axis));
    }
}
