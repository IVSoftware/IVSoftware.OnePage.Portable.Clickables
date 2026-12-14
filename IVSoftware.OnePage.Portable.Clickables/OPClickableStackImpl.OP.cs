using StdOnePageXAttributeName = IVSoftware.OnePage.Portable.Interface.Enums.StdOnePageXAttributeName;
using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Enums;
using IVSoftware.OnePage.Portable.Mappable.Events;
using IVSoftware.OnePage.Portable.Mappable.PCI;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;

namespace IVSoftware.OnePage.Portable.Clickables
{


    /// <summary>
    /// Owns this component's portable behavior through the shared mappable base.
    /// </summary>
    public partial class OPClickableStackImpl
        : OPMappableImpl
        , IOnePagePortableContext
    {
        /// <summary>
        /// Discovers the platform peer through the shared construction pipeline.
        /// </summary>
        public OPClickableStackImpl() : this(null) { }

        /// <summary>
        /// Retains the supplied platform peer without discovering another.
        /// </summary>
        public OPClickableStackImpl(IOnePagePlatformContext? platformContext)
            : base(platformContext)
        {
        }

        /// <summary>
        /// Exposes the platform peer through the shared component contract.
        /// </summary>
        public new IOnePageClickableStack? PlatformContext
        {
            get => (IOnePageClickableStack?)base.PlatformContext;
        }

        public override XBoundAttribute XBA
        {
            get
            {
                if (_xba is null)
                {
                    _xba = new XBoundAttribute(
                        name: nameof(StdOnePageXAttributeName.opstk),
                        tag: this);
                }
                return _xba;
            }
        }
        XBoundAttribute? _xba = null;
    }
}
