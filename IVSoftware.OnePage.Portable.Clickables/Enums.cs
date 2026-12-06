using IVSoftware.OnePage.Portable.Clickables.Enums;
using IVSoftware.OnePage.Portable.Mappable.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Clickables
{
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
    }
}
