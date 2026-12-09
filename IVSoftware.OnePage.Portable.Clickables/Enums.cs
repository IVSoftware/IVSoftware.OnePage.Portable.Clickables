using IVSoftware.OnePage.Portable.Clickables.Enums;
using IVSoftware.OnePage.Portable.Mappable.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Clickables
{
    /// <summary>
    /// Describes the portable layout direction of a clickable stack.
    /// </summary>
    public enum ClickableStackOrientation
    {
        Horizontal = 0,
        Vertical = 1,
    }

    public enum CommandBarStackDesignTimeStyle
    {
        [OnePagePreset(typeof(Empty))]
        Hidden,

        [OnePagePreset(typeof(Blank))]
        Blank,

        [OnePagePreset(typeof(AddEditDeleteMore))]
        AddEditDeleteMore,
    }

    public enum ModalStackDesignTimeStyle
    {
        [OnePagePreset(typeof(Empty))]
        Hidden,

        [OnePagePreset(typeof(Blank1x))]
        Blank1x,

        [OnePagePreset(typeof(Blank2x))]
        Blank2x,

        [OnePagePreset(typeof(Blank3x))]
        Blank3x,

        [OnePagePreset(typeof(ApplyCancel))]
        ApplyCancel,

        [OnePagePreset(typeof(ApplyCancelLink))]
        ApplyCancelLink,
    }

    /// <summary>
    /// Indicates that the character should be rendered literally
    /// </summary>
    /// <remarks>
    /// This sentinel is intentionally empty.
    /// </remarks>
    public enum GlyphLiteral { }
}
