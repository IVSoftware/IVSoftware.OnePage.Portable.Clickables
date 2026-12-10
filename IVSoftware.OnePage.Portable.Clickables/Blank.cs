using IVSoftware.OnePage.Portable.Mappable.Attributes;
using IVSoftware.Portable.Xml.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Clickables.Enums
{
    /// <summary>
    /// A stack configuration value that "populates" a clickable 
    /// stack with 0 buttons, causing the auto height to collapse.
    /// </summary>
    public enum Empty { }

    /// <summary>
    /// No clickables, but IsVisible and blank. Valid only for horizontal stacks.
    /// </summary>
    [OnePageConstraint(Usage.HorizontalStackOrientation), DualKeyLookupIgnore]
    public enum Blank
    {
        [OnePageIgnore]
        _1,
    }

    /// <summary>
    /// No clickables, but IsVisible and blank. Sized for one vertical modal button.
    /// </summary>
    [OnePageConstraint(Usage.VerticalStackOrientation), DualKeyLookupIgnore]
    public enum Blank1x
    {
        [OnePageIgnore]
        _1,
    }

    /// <summary>
    /// No clickables, but IsVisible and blank. Sized for two vertical modal buttons.
    /// </summary>
    [OnePageConstraint(Usage.VerticalStackOrientation), DualKeyLookupIgnore]
    public enum Blank2x
    {
        [OnePageIgnore]
        _1,

        [OnePageIgnore]
        _2,
    }

    /// <summary>
    /// No clickables, but IsVisible and blank. Sized for three vertical modal buttons.
    /// </summary>
    [OnePageConstraint(Usage.VerticalStackOrientation), DualKeyLookupIgnore]
    public enum Blank3x
    {
        [OnePageIgnore]
        _1,

        [OnePageIgnore]
        _2,

        [OnePageIgnore]
        _3,
    }
}
