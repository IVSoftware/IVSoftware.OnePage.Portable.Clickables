using IVSoftware.OnePage.Portable.Mappable.Attributes;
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
    // [OnePageAutoHeight(false), OnePageConstraint(Usage.HorizontalStackOrientation)]
    public enum Blank
    {
        [OnePageIgnore]
        _1,
    }

#if false

    /// <summary>
    /// No clickables, but IsVisible and blank. Sized for one vertical modal button.
    /// </summary>
    [OnePageAutoHeight(false), OnePageConstraint(Usage.VerticalStackOrientation)]
    public enum Blank1x
    {
        [OnePageIgnore]
        _1,
    }

    /// <summary>
    /// No clickables, but IsVisible and blank. Sized for two vertical modal buttons.
    /// </summary>
    [OnePageAutoHeight(false), OnePageConstraint(Usage.VerticalStackOrientation)]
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
    [OnePageAutoHeight(false), OnePageConstraint(Usage.VerticalStackOrientation)]
    public enum Blank3x
    {
        [OnePageIgnore]
        _1,

        [OnePageIgnore]
        _2,

        [OnePageIgnore]
        _3,
    }
#endif
}
