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
        [OnePagePreset<Empty>()]
        Hidden,

        [OnePagePreset<Blank>()]
        Blank,

        [OnePagePreset<AddEditDeleteMore>()]
        AddEditDeleteMore,
    }

    public enum ModalStackDesignTimeStyle
    {
        [OnePagePreset<Empty>()]
        Hidden,

        [OnePagePreset<Blank>()]
        Blank1x,

        [OnePagePreset<Blank2x>()]
        Blank2x,

        [OnePagePreset<Blank3x>()]
        Blank3x,

        [OnePagePreset<ApplyCancel>()]
        ApplyCancel,

        [OnePagePreset<ApplyCancelLink>()]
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
