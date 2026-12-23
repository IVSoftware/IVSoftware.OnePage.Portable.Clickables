#if DEBUG || USE_STAGED
// Retire when Portable.Interface beta.10 supplies these declarations.
using System;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.Attributes.Staged
{
    /// <summary>
    /// Styles the vertical content of a non-square button, regardless of stack orientation.
    /// </summary>
    /// <remarks>
    /// GlyphPlusText places the glyph above the caption unless GlyphOnBottom is also set.
    /// GlyphOnBottom alone leaves the caption text-only.
    /// </remarks>
    [Flags]
    public enum OnePageVButtonAppearance
    {
        Button = 0,
        Link = 1 << 0,
        GlyphPlusText = 1 << 1,
        GlyphOnBottom = 1 << 2,
    }

    [AttributeUsage(AttributeTargets.Enum, AllowMultiple = false, Inherited = false)]
    public class OnePageVButtonAppearanceAttribute : OnePageAttribute
    {
        public OnePageVButtonAppearanceAttribute(OnePageVButtonAppearance style)
        {
            Style = style;
        }

        public OnePageVButtonAppearance Style { get; }
    }
}
#endif
