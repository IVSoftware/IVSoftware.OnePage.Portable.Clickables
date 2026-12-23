using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.Views;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System.ComponentModel;
using StdOnePageXAttributeName = IVSoftware.OnePage.Portable.Interface.Mappable.Enums.StdOnePageXAttributeName;

namespace IVSoftware.OnePage.Portable.Clickables
{

    /// <summary>
    /// Owns this component's portable behavior through the shared mappable base.
    /// </summary>
    [Agent(AgentGuidance.ExplicitlyNotApproved)]
    public partial class OPMenuDrawerImpl
    : OPMappableImpl
    , IOnePagePortableContext
    {
        /// <summary>
        /// Discovers the platform peer through the shared construction pipeline.
        /// </summary>
        public OPMenuDrawerImpl() : this(null) { }

        /// <summary>
        /// Retains the supplied platform peer without discovering another.
        /// </summary>		
        [Agent(AgentGuidance.ExplicitlyNotApproved)]
        public OPMenuDrawerImpl(IOnePagePlatformContext? platformContext)
            : base(platformContext)
        { }

        /// <summary>
        /// Provides a stable default identity allocated once per instance.
        /// </summary>
        /// <remarks>
        /// The property initializer calls Auto() once during construction.
        /// An expression-bodied getter would allocate on every read, changing
        /// OnePageId while its backing field remains null.
        /// </remarks>
        public override Enum DefaultOnePageId { get; } = OPMenuDrawerId.Create.Auto();

        /// <summary>
        /// Exposes the platform peer through the shared component contract.
        /// </summary>		
        [Agent(AgentGuidance.ExplicitlyNotApproved)]
        public new IOnePageMenuDrawer? PlatformContext
        {
            get => (IOnePageMenuDrawer?)base.PlatformContext;
        }

        /// <summary>
        /// Keeps component-specific reactions within the shared property authority epoch.
        /// </summary>		
        [Agent(AgentGuidance.ExplicitlyNotApproved)]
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
