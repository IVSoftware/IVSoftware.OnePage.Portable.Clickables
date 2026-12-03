using IVSoftware.OnePage.Portable.Enums;
using IVSoftware.OnePage.Portable.PCI;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace IVSoftware.OnePage.Portable
{

    public enum OPClickableId { Create, }

    public interface IOPClickable
    : IOnePageMappable
    { }

    /// <summary>
    /// Owns this component's portable behavior through the shared mappable base.
    /// </summary>
    public partial class OPClickableImpl : OPMappableImpl, IOPClickable
    {
        /// <summary>
        /// Discovers the platform peer through the shared construction pipeline.
        /// </summary>
        public OPClickableImpl() : this(null) { }

        /// <summary>
        /// Retains the supplied platform peer without discovering another.
        /// </summary>
        public OPClickableImpl(IOnePagePlatformContext? platformContext)
            : base(platformContext)
        {
            if(this.TryGetIMappableDerived(out var iop))
            {

            }
        }

        /// <summary>
        /// Exposes the platform peer through the shared component contract.
        /// </summary>
        public new IOPClickable? PlatformContext
        {
            get => (IOPClickable?)base.PlatformContext;
        }

        /// <summary>
        /// Keeps component-specific reactions within the shared property authority epoch.
        /// </summary>
        protected override void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            var auth = PCIAuthorities[e.PropertyName ?? string.Empty];
            using (auth.RequestAuthority(Provenance.Portable))
            {
                base.OnPropertyChanged(sender, e);

            }
        }
    }
}
