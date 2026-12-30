using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Events;
using IVSoftware.OnePage.Portable.Mappable.Events;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.Portable;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Clickables
{
    /// <summary>
    /// Owns portable clickable state and gesture dispatch.
    /// </summary>
    public partial class OPClickableImpl : OPMappableImpl, IOnePageClickable
    {
        IOnePagePCIAuthorityDictionary IOnePageClickable.PCIAuthorities => PCIAuthorities;

        public event EventHandler? Clicked;
        public event EventHandler? Pressed;
        public event EventHandler<ClickableEventArgs>? LongPressed;
        public event EventHandler? Released;

        /// <summary>
        /// Dispatches input while consuming clicks that follow a completed long press.
        /// </summary>
        public void PerformClickableEvent(IOnePageClickable sender, ClickableEventArgs e)
        {
            if (e.EventType == ClickableEventType.Clicked && IsLongPress)
            {
                e.Handled = true;
                return;
            }

            if (!e.TryBeginClickableWalk(this)) return;

            switch (e.EventType)
            {
                case ClickableEventType.Pressed:
                    WDTLongPressed.StartOrRestart();
                    OnPressed(e);
                    break;
                case ClickableEventType.Clicked:
                    OnClicked(e);
                    break;
                case ClickableEventType.LongPressed:
                    WDTLongPressed?.Cancel();
                    IsLongPress = true;
                    OnLongPressed(e);
                    break;
                case ClickableEventType.Released:
                    _wdtLongPress?.Cancel();
                    OnReleased(e);                    
                    break;
                default:
                    this.ThrowHard<NotSupportedException>($"The {e.EventType.ToFullKey()} case is not supported.");
                    return;
            }

            if (e.Scope != WalkScope.Self && e.CanContinueWalk)
                WalkSinks(e);
            if (e.EventType == ClickableEventType.Clicked)
                OnClickCompleted(e);
        }

        protected virtual void OnClickCompleted(ClickableEventArgs e) { }

        protected virtual void OnPressed(ClickableEventArgs e)
        {
            Pressed?.Invoke(this, e);
        }

        protected virtual void OnClicked(ClickableEventArgs e)
        {
            Clicked?.Invoke(this, e);
        }

        protected virtual void OnLongPressed(ClickableEventArgs e)
        {
            LongPressed?.Invoke(this, e);
        }

        protected virtual void OnReleased(ClickableEventArgs e)
        {
            Released?.Invoke(this, e);
        }

        protected virtual void WalkSinks(ClickableEventArgs e)
        {
            var route = Sinks(XOP.Attributes());
            if (e.Scope == WalkScope.Ancestors)
                route = route.Concat(AncestorSinks());

            // A click can replace the displayed menu. Finish this walk on its original route.
            var sinks = route.Where(sink => !ReferenceEquals(sink, this)).ToArray();
            foreach (var sink in sinks)
            {
                sink.SinkClickableEvent(this, e);
                if (!e.CanContinueWalk) break;
            }
        }

        private protected virtual IEnumerable<IOnePageClickableSink> AncestorSinks()
            => Sinks(XOP.Ancestors().Attributes());

        private protected static IEnumerable<IOnePageClickableSink> Sinks(IEnumerable<XAttribute> attributes)
            => attributes.OfType<XBoundAttribute>().Select(a => a.Tag).OfType<IOnePageClickableSink>();

        /// <summary>
        /// Permits ancestor walking at runtime; a member's declarative opt-out still takes precedence.
        /// </summary>
        public bool IsOnePageClickableSource
        {
            get => _isOnePageClickableSource;
            set
            {
                if (!Equals(_isOnePageClickableSource, value))
                {
                    _isOnePageClickableSource = value;
                    OnPropertyChanged();
                }
            }
        }
        bool _isOnePageClickableSource = true;


        /// <summary>
        /// Reports whether the current press reached the long-press threshold.
        /// </summary>
        /// <remarks>
        /// The value survives release so a following click is suppressed.
        /// The next press resets it.
        /// </remarks>
        public bool IsLongPress
        {
            get => _isLongPress;
            private set
            {
                if (_isLongPress != value)
                {
                    _isLongPress = value;
                    OnPropertyChanged();
                }
            }
        }
        private bool _isLongPress;

        public bool WidthTracksHeight
        {
            get => _widthTracksHeight;
            set
            {
                if (_widthTracksHeight != value)
                {
                    _widthTracksHeight = value;
                    OnPropertyChanged();
                }
            }
        }
        private bool _widthTracksHeight;

        public TimeSpan LongPressDelay
        {
            get => _longPressedDelay;
            set
            {
                // Minimum value is clamped
                if (value >= MINIMUM_LONG_PRESSED_DELAY && !Equals(_longPressedDelay, value))
                {
                    _longPressedDelay = value;
                    WDTLongPressed.Interval = value;
                    OnPropertyChanged();
                }
            }
        }
        TimeSpan _longPressedDelay = TimeSpan.FromSeconds(0.5);
        readonly TimeSpan MINIMUM_LONG_PRESSED_DELAY = TimeSpan.FromSeconds(0.25);

        public WatchdogTimer WDTLongPressed
        {
            get
            {
                if (_wdtLongPress is null)
                {
                    _wdtLongPress = new WatchdogTimer { Interval = LongPressDelay };
                    WDTLongPressed.EpochInitialized += (sender, e) => IsLongPress = false;
                    WDTLongPressed.RanToCompletion += (sender, _) =>
                    {
                        // Enter through the attached clickable just like native input so
                        // its default command can observe the completed portable walk.
                        var source = PlatformContext as IOnePageClickable ?? this;
                        source.PerformClickableEvent(this, new ClickableEventArgs(this, ClickableEventType.LongPressed));
                    };
                }
                return _wdtLongPress;
            }
        }

        private WatchdogTimer? _wdtLongPress;
    }
}
