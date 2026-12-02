using IVSoftware.OnePage.Portable.Events;
using IVSoftware.Portable;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable
{
    /// <summary>
    /// Owns portable clickable state and gesture dispatch.
    /// </summary>
    public class OPClickableImpl : OPMappableImpl, IOnePageClickable
    {
        public OPClickableImpl() { }


        /// <summary>
        /// Creates the portable clickable on the platform peer's existing XOP.
        /// </summary>
        public OPClickableImpl(IOnePagePlatformContext platformContext)
            : base((platformContext ?? throw new ArgumentNullException(nameof(platformContext))))
        {
        }

        public new IOnePageClickable? PlatformContext
        {
            get => (IOnePageClickable?)base.PlatformContext;
        }
        public event EventHandler? Clicked;
        public event EventHandler? Pressed;
        public event EventHandler<ClickableEventArgs>? LongPressed;
        public event EventHandler? Released;

        public async Task PerformClickableEvent(object? sender, ClickableEventArgs e)
        {
            switch (e.EventType)
            {
                case ClickableEventType.Pressed:
                    IsLongPress = false;
                    Pressed?.Invoke(this, e);
                    break;
                case ClickableEventType.Clicked:
                    Clicked?.Invoke(this, e);
                    break;
                case ClickableEventType.LongPressed:
                    IsLongPress = true;
                    LongPressed?.Invoke(sender, e);
                    break;
                case ClickableEventType.Released:
                    Released?.Invoke(this, e);
                    break;
                default:
                    this.ThrowHard<NotSupportedException>($"The {e.EventType.ToFullKey()} case is not supported.");
                    break;
            }
        }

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
        bool _isOnePageClickableSource = false;

        protected virtual async Task WalkSinksAsync(ClickableEventArgs e)
        {
            foreach (XElement ancestor in XOP.AncestorsAndSelf())
            {
                if (ancestor.To<IOnePageClickableSink>() is { } sink)
                {
                    await sink.SinkClickableEvent(this, e);
                    if (e.Handled)
                    {
                        break;
                    }
                }
            }
        }


        /// <summary>
        /// Reports whether the current press reached the long-press threshold.
        /// </summary>
        /// <remarks>
        /// The value survives release so a following click can observe it.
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
            get => _longPressDelay;
            set
            {
                if (_longPressDelay != value)
                {
                    _longPressDelay = value;
                    WDTLongPress.Interval = value;
                    OnPropertyChanged();
                }
            }
        }
        private TimeSpan _longPressDelay = TimeSpan.FromSeconds(0.4);

        public WatchdogTimer WDTLongPress
        {
            get
            {
                if (_wdtLongPress is null)
                {
                    _wdtLongPress = new WatchdogTimer { Interval = LongPressDelay };
                    WDTLongPress.RanToCompletion += async (sender, _) =>
                    {
                        await PerformClickableEvent(
                            sender,
                            new ClickableEventArgs(ClickableEventType.LongPressed));
                    };
                    Pressed += (sender, e) => WDTLongPress.StartOrRestart();
                    Released += (sender, e) => WDTLongPress.Cancel();
                }
                return _wdtLongPress;
            }
        }

        private WatchdogTimer? _wdtLongPress;

    }
}
