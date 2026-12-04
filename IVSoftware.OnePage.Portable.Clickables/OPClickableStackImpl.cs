using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.OnePage.Portable.Clickables;
using IVSoftware.OnePage.Portable.Mappable.Enums;
using IVSoftware.OnePage.Portable.Mappable.PCI;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace IVSoftware.OnePage.Portable.Clickables
{
    public enum OPClickableStackId { Create, }


    /// <summary>
    /// Owns this component's portable behavior through the shared mappable base.
    /// </summary>
    public partial class OPClickableStackImpl : OPMappableImpl, IOnePageClickableStack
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
            if (
                this.GetDerivedIMappable()
                is { IsInterface: true } type
                && type == typeof(IOnePageClickableStack))
            {
                XOP.SetBoundAttributeValue(this, StdOnePageXAttributeName.opcstk);
            }
        }

        /// <summary>
        /// Exposes the platform peer through the shared component contract.
        /// </summary>
        public new IOnePageClickableStack? PlatformContext
        {
            get => (IOnePageClickableStack?)base.PlatformContext;
        }

        public Type? StackConfig => throw new NotImplementedException();


        public void Configure<T>() where T : struct, Enum
        {
            var auth = PortableContext.PCIAuthorities[nameof(Configure) ?? string.Empty];
            using (auth.RequestAuthority(Provenance.Portable))
            {
                ConfigurePortable();
                if (auth.Authority == Provenance.Portable)
                {
                    PlatformContext?.Configure<T>();
                }
            }
        }

        public void Configure(Type? type)
        {
            var auth = PortableContext.PCIAuthorities[nameof(Configure) ?? string.Empty];
            using (auth.RequestAuthority(Provenance.Portable))
            {
                ConfigurePortable();
                PlatformContext?.Configure(type);
            }
        }
        private void ConfigurePortable()
        {

        }
    }
}
