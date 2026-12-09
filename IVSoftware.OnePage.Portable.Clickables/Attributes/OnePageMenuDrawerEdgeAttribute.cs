using IVSoftware.OnePage.Portable.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Views;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Clickables.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public class OnePageMenuDrawerEdgeAttribute(MenuDrawerEdge edge) : OnePageAttribute
    {
        MenuDrawerEdge Edge => edge;
    }
}
