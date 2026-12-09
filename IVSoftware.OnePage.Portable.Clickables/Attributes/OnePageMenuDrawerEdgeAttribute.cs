using IVSoftware.OnePage.Portable.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Views;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Clickables.Attributes
{
    /// <summary>
    /// Declares the presentation edge for an enum-configured menu drawer.
    /// </summary>
    [AttributeUsage(AttributeTargets.Enum)]
    public class OnePageMenuDrawerEdgeAttribute(MenuDrawerEdge edge) : OnePageAttribute
    {
        /// <summary>
        /// Exposes the declared menu drawer edge.
        /// </summary>
        public MenuDrawerEdge Edge => edge;
    }
}
