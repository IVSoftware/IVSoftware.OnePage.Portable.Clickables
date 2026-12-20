#if DEBUG || USE_STAGED
// Retire when Portable.Interface beta.10 supplies these declarations.
using System;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.Attributes.Staged
{
    /// <summary>
    /// Styles the horizontal content of a non-square button, regardless of stack orientation.
    /// </summary>
    /// <remarks>
    /// GlyphPlusText places the glyph on the left unless GlyphOnRight is also set.
    /// GlyphOnRight alone leaves the caption text-only.
    /// </remarks>
    [Flags]
    public enum OnePageHButtonAppearance
    {
        Button = 0,
        Link = 1 << 0,
        GlyphPlusText = 1 << 1,
        GlyphOnRight = 1 << 2,
    }

    [AttributeUsage(AttributeTargets.Enum, AllowMultiple = false, Inherited = false)]
    public class OnePageHButtonAppearanceAttribute : OnePageAttribute
    {
        public OnePageHButtonAppearanceAttribute(OnePageHButtonAppearance style)
        {
            Style = style;
        }

        public OnePageHButtonAppearance Style { get; }
    }

}
#endif
