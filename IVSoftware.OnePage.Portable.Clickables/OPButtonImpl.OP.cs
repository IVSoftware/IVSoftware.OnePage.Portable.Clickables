using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.Portable.Xml.Linq;
using System.ComponentModel;
using StdOnePageXAttributeName = IVSoftware.OnePage.Portable.Interface.Mappable.Enums.StdOnePageXAttributeName;

namespace IVSoftware.OnePage.Portable.Clickables
{

    /// <summary>
    /// Owns this component's portable behavior through the shared mappable base.
    /// </summary>
    public partial class OPButtonImpl : OPClickableImpl, IOnePageButton
    {
        /// <summary>
        /// Discovers the platform peer through the shared construction pipeline.
        /// </summary>
        public OPButtonImpl() : this(null) { }

        /// <summary>
        /// Retains the supplied platform peer without discovering another.
        /// </summary>
        public OPButtonImpl(IOnePagePlatformContext? platformContext)
            : base(platformContext)
        {
        }

        /// <summary>
        /// Exposes the platform peer through the shared component contract.
        /// </summary>
        public new IOnePageButton? PlatformContext
        {
            get => (IOnePageButton?)base.PlatformContext;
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

        /// <summary>
        /// Retain the glyph fraction in range, or null to use the presentation default.
        /// </summary>
        [AgentSkill(
            "Authoring AgentSkill annotations",
            "Left-justify skill notes, as demonstrated here.",
            "Use the first argument to name the skill.",
            "Use subsequent arguments for individual teaching points.")]
        [AgentSkill(
            "Encapsulate property behavior",
            "Keep logic used by one accessor inside that accessor, including factory getter setup.",
            "When local functions are called for, wrap them in #region L o c a l F x and #endregion L o c a l F x.",
            "Normalize setter input before comparing, storing and notifying.")]
        public double? GlyphAutoPadding
        {
            get => _glyphAutoPadding;
            set
            {
                value = value switch
                {
                    double.NaN => null,
                    < 0.5 => 0.5,
                    > 1.0 => 1.0,
                    _ => value,
                };
                if (!Equals(_glyphAutoPadding, value))
                {
                    _glyphAutoPadding = value;
                    OnPropertyChanged();
                }
            }
        }
        double? _glyphAutoPadding = default;
    }
}
