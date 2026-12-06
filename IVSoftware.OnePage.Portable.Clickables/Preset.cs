using IVSoftware.OnePage.Portable.Demo.ClickableStack;
using IVSoftware.OnePage.Portable.Mappable.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Clickables
{
    public enum ApplyCancel
    {
        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Checked)]
        Apply,

        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Unchecked)]
        Cancel,
    }

    public enum SaveClose
    {
        Save,
        Close,
    }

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
