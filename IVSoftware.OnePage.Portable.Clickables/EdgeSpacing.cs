using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
namespace IVSoftware.OnePage.Portable.Clickables
{
    /// <summary>
    /// Carries portable edge spacing in the platform's logical layout units.
    /// </summary>
    public struct EdgeSpacing
    {
        public double Left { get; set; }
        public double Top { get; set; }
        public double Right { get; set; }
        public double Bottom { get; set; }

        public EdgeSpacing(double uniform) : this(uniform, uniform, uniform, uniform) { }

        public EdgeSpacing(double horizontal, double vertical)
            : this(horizontal, vertical, horizontal, vertical) { }

        public EdgeSpacing(double left, double top, double right, double bottom)
        {
            Left = left;
            Top = top;
            Right = right;
            Bottom = bottom;
        }
    }
}
