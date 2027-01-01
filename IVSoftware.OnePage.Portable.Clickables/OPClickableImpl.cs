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

        /// <summary>Physical input and raw notifications run before any queued work.</summary>
        public void PerformClickableEvent(IOnePageClickable sender, ClickableEventArgs e)
            => PerformClickableEvent(sender, e, null);

        /// <summary>Run the platform default only after the transaction permits it.</summary>
        public void PerformClickableEvent(IOnePageClickable sender, ClickableEventArgs e, Action? executeDefault)
        {
            var queue = GestureQueue;
            if (!Admit(e, queue)) return;

            var completion = new TaskCompletionSource<object?>(TaskCreationOptions.RunContinuationsAsynchronously);
            // Start registered delegates on the dispatching thread as soon as the turn opens.
            var turn = new TaskCompletionSource<object?>();
            var previous = queue.Reserve(completion.Task);
            e.TrackWalk(turn.Task, completion.Task);
            Interlocked.Increment(ref _pending);
            IOnePageClickableSink[] sinks = Array.Empty<IOnePageClickableSink>();
            try
            {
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
                        _wdtLongPress?.Cancel();
                        IsLongPress = true;
                        OnLongPressed(e);
                        break;
                    case ClickableEventType.Released:
                        _wdtLongPress?.Cancel();
                        OnReleased(e);
                        break;
                    default:
                        throw new NotSupportedException($"Unsupported input {e.EventType}.");
                }

                // A later click may replace a drawer or detach this button.
                if (e.Scope != WalkScope.Self && e.CanContinueWalk) sinks = CaptureSinks(e);
            }
            catch (Exception ex)
            {
                turn.TrySetCanceled();
                if (e.EventType == ClickableEventType.Pressed && queue.Pressed == this)
                {
                    queue.Pressed = null;
                    _pressed = false;
                    _wdtLongPress?.Cancel();
                }
                // Even failed raw input must not let its successor jump the queue.
                _ = DeliverAsync(ex);
                throw;
            }

            _ = DeliverAsync();
            // Preserve synchronous diagnostics for a fully synchronous portable walk.
            if (completion.Task.IsFaulted) completion.Task.GetAwaiter().GetResult();

            async Task DeliverAsync(Exception? failure = null)
            {
                try
                {
                    // A failed earlier gesture belongs to its caller. It cannot poison the FIFO.
                    if (!previous.IsCompleted) await Task.WhenAny(previous);
                    if (failure != null) return;
                    if (base.PlatformContext is IOnePageClickable && SynchronizationContext.Current != null)
                        await Task.Yield();
                    turn.SetResult(null);
                    await e.WhenWorkCompletesAsync();
                    foreach (var sink in sinks)
                    {
                        if (!e.CanContinueWalk) break;
                        sink.SinkClickableEvent(this, e);
                        await e.WhenWorkCompletesAsync();
                    }
                    if (e.EventType == ClickableEventType.Clicked) OnClickCompleted(e);
                    if (e.CanExecuteDefault) executeDefault?.Invoke();
                    await e.WhenWorkCompletesAsync();
                }
                catch (Exception ex)
                {
                    failure = ex;
                    // A throwing sink may already have started sibling work.
                    try { await e.WhenWorkCompletesAsync(); }
                    catch { /* Preserve the original walk failure. */ }
                }
                finally
                {
                    Interlocked.Decrement(ref _pending);
                    if (failure is OperationCanceledException) completion.TrySetCanceled();
                    else if (failure != null) completion.TrySetException(failure);
                    else completion.TrySetResult(null);
                }
            }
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

        protected virtual IOnePageClickableSink[] CaptureSinks(ClickableEventArgs e)
        {
            var route = Sinks(XOP.Attributes());
            if (e.Scope == WalkScope.Ancestors)
                route = route.Concat(AncestorSinks());

            // A click can replace the displayed menu. Finish this walk on its original route.
            return route.Where(sink => !ReferenceEquals(sink, this)).ToArray();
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
                        if (!_pressed) return;
                        // Enter through the attached clickable just like native input so
                        // its default command can observe the completed portable walk.
                        var source = base.PlatformContext as IOnePageClickable ?? this;
                        source.PerformClickableEvent(this, new ClickableEventArgs(this, ClickableEventType.LongPressed));
                    };
                }
                return _wdtLongPress;
            }
        }

        private WatchdogTimer? _wdtLongPress;
    }
}
