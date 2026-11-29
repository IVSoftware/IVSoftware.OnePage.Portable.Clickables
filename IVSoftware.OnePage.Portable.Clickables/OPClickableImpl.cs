using IVSoftware.OnePage.Portable.Events;
using IVSoftware.Portable;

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

        public event EventHandler? Clicked;
        public event EventHandler? Pressed;
        public event EventHandler? LongPressed;
        public event EventHandler? Released;
        public event EventHandler<OnePagePointerEventArgs>? PointerEntered;
        public event EventHandler<OnePagePointerEventArgs>? PointerMoved;
        public event EventHandler<OnePagePointerEventArgs>? PointerExited;
        public event EventHandler<OnePagePointerEventArgs>? PointerProximityChanged;
        public event EventHandler<OnePagePanEventArgs>? PanStarted;
        public event EventHandler<OnePagePanEventArgs>? PanUpdated;
        public event EventHandler<OnePagePanEventArgs>? PanCompleted;
        public event EventHandler<OnePagePanEventArgs>? PanCanceled;

        public async Task PerformClickableEvent(object? sender, ClickableEventArgs e)
        {
            var inputRevision = _inputRevision;
            if (e.EventType is ClickableEventType.Pressed or ClickableEventType.PanStarted)
                inputRevision = ++_inputRevision;
            OnePagePointerEventArgs? pointer = null;
            OnePagePanEventArgs? pan = null;
            switch (e.EventType)
            {
                case ClickableEventType.PointerEntered:
                case ClickableEventType.PointerMoved:
                case ClickableEventType.PointerExited:
                case ClickableEventType.PointerProximityChanged:
                    pointer = e.NativeEventArgs as OnePagePointerEventArgs
                        ?? throw new ArgumentException("Pointer input requires OnePagePointerEventArgs.", nameof(e));
                    break;
                case ClickableEventType.PanStarted:
                case ClickableEventType.PanUpdated:
                case ClickableEventType.PanCompleted:
                case ClickableEventType.PanCanceled:
                    var input = e.NativeEventArgs as OnePagePanEventArgs
                        ?? throw new ArgumentException("Pan input requires OnePagePanEventArgs.", nameof(e));
                    if (e.EventType == ClickableEventType.PanStarted)
                    {
                        if (_panFrame?.GestureId == input.GestureId) return;
                        if (_panFrame is { } previous)
                        {
                            await PerformClickableEvent(sender,
                                new ClickableEventArgs(previous, ClickableEventType.PanCanceled));
                            if (inputRevision != _inputRevision) return;
                        }
                    }
                    else if (_panFrame is null || _panFrame.GestureId != input.GestureId)
                    {
                        // Expected late updates and repeated settlement do not revive an old gesture.
                        return;
                    }

                    var origin = _panFrame?.Origin ?? _pressPointer?.Position ?? input.Origin;
                    var originButtons = _panFrame?.OriginMouseButtons ?? _pressPointer?.MouseButtons ?? input.OriginMouseButtons;
                    var delta = new OPPoint(input.Position.X - origin.X, input.Position.Y - origin.Y);
                    var direction = OnePagePointerDirection.None;
                    if (delta.X < 0) direction |= OnePagePointerDirection.Left;
                    if (delta.X > 0) direction |= OnePagePointerDirection.Right;
                    if (delta.Y < 0) direction |= OnePagePointerDirection.Up;
                    if (delta.Y > 0) direction |= OnePagePointerDirection.Down;
                    pan = new OnePagePanEventArgs
                    {
                        GestureId = input.GestureId,
                        Origin = origin,
                        Position = input.Position,
                        Delta = delta,
                        Direction = direction,
                        MouseButtons = input.MouseButtons,
                        OriginMouseButtons = originButtons,
                        NearEdges = input.NearEdges,
                    };
                    // Keep the wrapper, handling state, and visit set identical for callers and sinks.
                    e.NativeEventArgs = pan;
                    break;
            }

            switch (e.EventType)
            {
                case ClickableEventType.Pressed:
                    if (_panFrame is { } previous)
                    {
                        await PerformClickableEvent(sender,
                            new ClickableEventArgs(previous, ClickableEventType.PanCanceled));
                        if (inputRevision != _inputRevision) return;
                    }
                    _suppressClick = false;
                    _pressPointer = e.NativeEventArgs as OnePagePointerEventArgs;
                    WDTLongPress.StartOrRestart();
                    Pressed?.Invoke(this, e);
                    break;
                case ClickableEventType.Clicked:
                    if (_suppressClick)
                    {
                        e.Handled = true;
                        return;
                    }
                    Clicked?.Invoke(this, e);
                    break;
                case ClickableEventType.LongPressed:
                    if (_suppressClick)
                    {
                        e.Handled = true;
                        return;
                    }
                    LongPressed?.Invoke(this, e);
                    break;
                case ClickableEventType.Released:
                    _pressPointer = null;
                    _wdtLongPress?.Cancel();
                    Released?.Invoke(this, e);
                    break;
                case ClickableEventType.PointerEntered:
                    if (!_isPointerOver)
                    {
                        _isPointerOver = true;
                        OnPropertyChanged(nameof(IsPointerOver));
                    }
                    PointerEntered?.Invoke(this, pointer!);
                    break;
                case ClickableEventType.PointerMoved:
                    PointerMoved?.Invoke(this, pointer!);
                    break;
                case ClickableEventType.PointerExited:
                    if (_isPointerOver)
                    {
                        _isPointerOver = false;
                        OnPropertyChanged(nameof(IsPointerOver));
                    }
                    PointerExited?.Invoke(this, pointer!);
                    break;
                case ClickableEventType.PointerProximityChanged:
                    PointerProximityChanged?.Invoke(this, pointer!);
                    break;
                case ClickableEventType.PanStarted:
                    _panFrame = pan;
                    _pressPointer = null;
                    _suppressClick = true;
                    _wdtLongPress?.Cancel();
                    OnPropertyChanged(nameof(IsPanning));
                    PanStarted?.Invoke(this, pan!);
                    break;
                case ClickableEventType.PanUpdated:
                    _panFrame = pan;
                    PanUpdated?.Invoke(this, pan!);
                    break;
                case ClickableEventType.PanCompleted:
                    _panFrame = null;
                    OnPropertyChanged(nameof(IsPanning));
                    PanCompleted?.Invoke(this, pan!);
                    break;
                case ClickableEventType.PanCanceled:
                    _panFrame = null;
                    OnPropertyChanged(nameof(IsPanning));
                    PanCanceled?.Invoke(this, pan!);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(e), e.EventType, "Unknown clickable event.");
            }

            if (this is IOnePageClickableSource source && source.XOP.Parent is not null)
            {
                await source.WalkSinksAsync(e);
            }
        }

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

        public string FontFamily
        {
            get => _fontFamily;
            set
            {
                if (!Equals(_fontFamily, value))
                {
                    _fontFamily = value;
                    OnPropertyChanged();
                }
            }
        }
        private string _fontFamily = "onepage-icons";

        OnePageModifier IOnePageClickable.Modifiers
            => Framework.RaiseEvent(this, new ModifiersRequestEventArgs()).Modifiers;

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
                    _wdtLongPress.RanToCompletion += async (sender, _) =>
                    {
                        await PerformClickableEvent(
                            sender,
                            new ClickableEventArgs(ClickableEventType.LongPressed));
                    };
                }

                return _wdtLongPress;
            }
        }

        /// <summary>
        /// Reports pointer presence maintained by portable enter and exit input.
        /// </summary>
        public bool IsPointerOver => _isPointerOver;

        /// <summary>
        /// Reports whether the portable owner has an unsettled pan gesture.
        /// </summary>
        public bool IsPanning => _panFrame is not null;

        /// <summary>
        /// Requests fresh platform button flags for this clickable through the framework.
        /// </summary>
        public OnePagePointerButton MouseButtons
            => Framework.RaiseEvent(this, new MouseButtonsRequestEventArgs()).MouseButtons;

        public Enum? Glyph
        {
            get => _glyph;
            set
            {
                if (!Equals(_glyph, value))
                {
                    _glyph = value;
                    OnPropertyChanged();
                }
            }
        }
        Enum? _glyph = default;


        private WatchdogTimer? _wdtLongPress;
        private bool _isPointerOver;
        private bool _suppressClick;
        private OnePagePointerEventArgs? _pressPointer;
        private OnePagePanEventArgs? _panFrame;
        private long _inputRevision;


    }
}
