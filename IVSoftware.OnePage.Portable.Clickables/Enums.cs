using IVSoftware.OnePage.Portable.Clickables.Enums;
using IVSoftware.OnePage.Portable.Mappable.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Clickables
{
    public enum CommandBarStackDesignTimeStyle
    {
        Hidden,
        Blank,
        AddEditDelete,
    }

    public enum ModalStackDesignTimeStyle
    {
        [OnePageModalPreset(typeof(Empty))]
        Hidden,

        [OnePageModalPreset(typeof(Blank1x))]
        Blank1x,

        [OnePageModalPreset(typeof(Blank2x))]
        Blank2x,

        [OnePageModalPreset(typeof(Blank3x))]
        Blank3x,

        [OnePageModalPreset(typeof(ApplyCancel))]
        ApplyCancel,
    }
}
