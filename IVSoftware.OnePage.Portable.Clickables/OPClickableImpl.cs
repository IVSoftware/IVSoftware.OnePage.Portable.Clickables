using IVSoftware.OnePage.Portable.Events;
using IVSoftware.Portable;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable
{
    /// <summary>
    /// Owns portable clickable state and gesture dispatch.
    /// </summary>
    public partial class OPClickableImpl : OPMappableImpl, IOnePageClickable
    {
        public event EventHandler? Clicked;
        public event EventHandler? Pressed;
        public event EventHandler<ClickableEventArgs>? LongPressed;
        public event EventHandler? Released;

        public void PerformClickableEvent(object? sender, ClickableEventArgs e)
        {
            if (IsOnePageClickableSource)
            {
                WalkSinks(e);
            }


            switch (e.EventType)
            {
                case ClickableEventType.Pressed:
                    IsLongPress = false;
                    WDTLongPress.StartOrRestart();
                    Pressed?.Invoke(this, e);
                    break;
                case ClickableEventType.Clicked:
                    Clicked?.Invoke(this, e);
                    break;
                case ClickableEventType.LongPressed:
                    _wdtLongPress?.Cancel();
                    IsLongPress = true;
                    LongPressed?.Invoke(this, e);
                    break;
                case ClickableEventType.Released:
                    _wdtLongPress?.Cancel();
                    Released?.Invoke(this, e);
                    break;
                default:
                    this.ThrowHard<NotSupportedException>($"The {e.EventType.ToFullKey()} case is not supported.");
                    break;
            }
        }

        protected virtual void WalkSinks(ClickableEventArgs e)
        {
            foreach (
                var sink in
                XOP.Attributes()
                .OfType<XBoundAttribute>()
                .Select(attribute => attribute.Tag)
                .OfType<IOnePageClickableSink>()
                .Where(_ => !ReferenceEquals(_, this))
                .ToArray())
            {
                sink.SinkClickableEvent(this, e);
                if (e.Handled)
                {
                    return;
                }
            }
            foreach (XElement ancestor in XOP.Ancestors())
            {
                if (ancestor.To<IOnePageClickableSink>() is { } sink)
                {
                    sink.SinkClickableEvent(this, e);
                    if (e.Handled)
                    {
                        break;
                    }
                }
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
            get => _longPressedDelay;
            set
            {
                // Minimum value is clamped
                if (value >= MINIMUM_LONG_PRESSED_DELAY && !Equals(_longPressedDelay, value))
                {
                    _longPressedDelay = value;
                    WDTLongPress.Interval = value;
                    OnPropertyChanged();
                }
            }
        }
        TimeSpan _longPressedDelay = TimeSpan.FromSeconds(0.5);
        readonly TimeSpan MINIMUM_LONG_PRESSED_DELAY = TimeSpan.FromSeconds(2.5);

        public WatchdogTimer WDTLongPress
        {
            get
            {
                if (_wdtLongPress is null)
                {
                    _wdtLongPress = new WatchdogTimer { Interval = LongPressDelay };
                    WDTLongPress.RanToCompletion += async (sender, _) =>
                    {
                        PerformClickableEvent(
                            sender,
                            new ClickableEventArgs(ClickableEventType.LongPressed));
                    };
                }
                return _wdtLongPress;
            }
        }

        private WatchdogTimer? _wdtLongPress;
    }
}
