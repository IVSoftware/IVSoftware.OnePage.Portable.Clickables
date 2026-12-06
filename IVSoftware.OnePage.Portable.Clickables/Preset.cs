using IVSoftware.Portable.Xml.Linq;
using IVSoftware.OnePage.Portable.Demo.ClickableStack;
using IVSoftware.OnePage.Portable.Mappable.Attributes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace IVSoftware.OnePage.Portable.Clickables
{
    [DualKeyLookupIgnore]
    public enum ApplyCancel
    {
        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Checked)]
        Apply,

        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Unchecked)]
        Cancel,
    }

    [DualKeyLookupIgnore]
    [OnePageButtonStyle(OnePageButtonStyle.Link)]
    public enum ApplyCancelLink
    {
        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Checked)]
        Apply,

        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Unchecked)]
        Cancel,
    }

    [DualKeyLookupIgnore]
    public enum SaveClose
    {
        Save,
        Close,
    }

    [DualKeyLookupIgnore]
    public enum AddEditDeleteMore
    {
        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Add)]
        Add,

        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Edit)]
        Edit,

        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Delete)]
        Delete,

        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.EllipsisHorizontal)]
        More,
    }
}
