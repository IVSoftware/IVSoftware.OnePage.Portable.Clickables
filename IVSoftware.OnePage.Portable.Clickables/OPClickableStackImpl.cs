using IVSoftware.OnePage.Portable.Mappable.Events;
using IVSoftware.OnePage.Portable.Clickables.Events;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.OnePage.Portable.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Mappable.Enums;
using IVSoftware.OnePage.Portable.Mappable.PCI;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq.XBoundObject;

namespace IVSoftware.OnePage.Portable.Clickables
{
    public enum OPClickableStackId { Create, }


    /// <summary>
    /// Owns this component's portable behavior through the shared mappable base.
    /// </summary>
    public partial class OPClickableStackImpl 
        : OPMappableImpl
        , IOnePageClickableStack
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
            DescendantClickableEvent += OnDescendantClickableEvent;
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

        /// <summary>
        /// Projects active button membership and order from this stack's XML children.
        /// </summary>
        public IReadOnlyList<OPButtonImpl> Buttons => XOP.Elements()
            .Select(element => element.To<OPButtonImpl>())
            .OfType<OPButtonImpl>()
            .ToArray();

        public Type? StackConfig => _stackConfig;
        Type? _stackConfig;

        /// <summary>
        /// Signals completed configuration after the portable model and platform composition are updated.
        /// </summary>
        public event EventHandler<ConfigurationChangedEventArgs> ConfigurationChanged = delegate { };
        public event EventHandler<ClickableEventArgs>? DescendantClickableEvent;

        public void Configure<T>() where T : struct, Enum => Configure(typeof(T));

        public void Configure(Type type) => Configure(type, new ConfigurationChangedEventArgs(type));

        private void Configure(Type type, ConfigurationChangedEventArgs args)
        {
            var auth = PCIAuthorities[nameof(Configure)];
            using (auth.RequestAuthority(
                Provenance.Portable,
                properties: new()
                {
                    { nameof(StdProvenanceDictionaryValue.RaiseConfigurationChanged), () => ConfigurationChanged?.Invoke(this, args) }
                }))
            {
                ConfigurePortable(type);
                if (auth.Authority == Provenance.Portable)
                {
                    PlatformContext?.Configure(type);
                    ConfigurationChanged?.Invoke(this, args);
                }
            }
        }

        private void ConfigurePortable(Type type)
        {
            if (!type.IsEnum)
            {
                this.ThrowHard<ArgumentException>("A stack configuration must be an enum type.");
                return;
            }
            if (Equals(_stackConfig, type))
            {
                return;
            }

            var previous = Buttons.ToDictionary(button => button.OnePageId);
            var members = type is null ? Array.Empty<Enum>() : Enum.GetValues(type)
                .Cast<Enum>()
                .Distinct()
                .Where(member => member.GetType().GetField(member.ToString())
                    ?.IsDefined(typeof(OnePageIgnoreAttribute), false) != true)
                .ToArray();
            var buttons = members.Select(member => previous.TryGetValue(member, out var existing)
                ? existing
                : new OPButtonImpl { OnePageId = member, IsOnePageClickableSource = true })
                .ToArray();

            // Complete the XML composition before notifying either peer's subscribers.
            foreach (var button in previous.Values)
            {
                button.XOP.Remove();
            }
            foreach (var button in buttons)
            {
                XOP.Add(button.XOP);
            }
            _stackConfig = type;
            ApplyButtonOrientation();
            OnPropertyChanged(nameof(StackConfig));
            OnPropertyChanged(nameof(Buttons));
            OnPropertyChanged(nameof(RowCount));
            OnPropertyChanged(nameof(StackHeight));
        }

        public void SinkClickableEvent(object sender, ClickableEventArgs e)
        {
            DescendantClickableEvent?.Invoke(sender, e);
        }

        /// <summary>
        /// Resolves a declared preset before applying its enum configuration.
        /// </summary>
        /// <remarks>
        /// Rejects missing preset metadata or a non-enum target before changing the stack.
        /// Valid presets use the existing type-based configuration and authority path.
        /// </remarks>
        public void Configure(Enum preset)
        {
            if (preset is null)
            {
                this.ThrowHard<ArgumentNullException>(nameof(preset));
            }
            else if (preset.GetOnePageAttribute<OnePagePresetAttribute>() is not { } attribute)
            {
                this.ThrowHard<ArgumentException>($"Stack preset '{preset}' must declare OnePagePresetAttribute.");
            }
            else if (attribute.Value is not { IsEnum: true } type)
            {
                this.ThrowHard<ArgumentException>($"Stack preset '{preset}' must reference an enum configuration type.");
            }
            else
            {
                Configure(type, new ConfigurationChangedEventArgs(preset));
            }
        }

        public ClickableStackOrientation Orientation
        {
            get => _orientation;
            set
            {
                if (!Equals(_orientation, value))
                {
                    _orientation = value;
                    ApplyButtonOrientation();
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(RowCount));
                    OnPropertyChanged(nameof(StackHeight));
                }
            }
        }
        ClickableStackOrientation _orientation = ClickableStackOrientation.Horizontal;

        /// <summary>
        /// Derives each active button's compact presentation from its owning stack.
        /// </summary>
        private void ApplyButtonOrientation()
        {
            foreach (var button in Buttons)
            {
                button.WidthTracksHeight = Orientation == ClickableStackOrientation.Horizontal;
            }
        }


        /// <summary>
        /// Overrides each visible row's height with a viewport fraction; null preserves native styling.
        /// </summary>
        /// <remarks>
        /// The height of each row when visible, regardless of the number of rows.
        /// For example, 0.07 requests seven percent, clamped to 48–72 DIPs per complete row.
        /// Row count affects total stack height, not the requested height of each row.
        /// Native HeightRequest sizes an entire control and is not an equivalent property.
        /// Nonfinite and nonpositive requests leave the previous setting intact.
        /// </remarks>
        public double? AutoRowHeight
        {
            get => _autoRowHeight;
            set
            {
                if (value is double fraction &&
                    (double.IsNaN(fraction) || double.IsInfinity(fraction) || fraction <= 0))
                {
                    return;
                }
                if (!Equals(_autoRowHeight, value))
                {
                    _autoRowHeight = value;
                    OnMetricsChanged();
                }
            }
        }
        double? _autoRowHeight;
    }
}
