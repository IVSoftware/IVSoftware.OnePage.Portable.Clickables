using IVSoftware.OnePage.Portable.Interface.Clickables.Events;

namespace IVSoftware.OnePage.Portable.Clickables;

partial class OPClickableImpl
{
    /// <summary>Admission belongs to the button, independently of radio selection.</summary>
    public bool IsLocked => _pressed || Volatile.Read(ref _pending) != 0;
    private int _pending;
    private bool _pressed;
    private bool _clicked;
    private bool _trailingClick;
    private bool _blocked;

    // Ordinary buttons own a queue. A radio group shares one queue and one physical press.
    private protected virtual WalkQueue GestureQueue => _queue ??= new();
    private WalkQueue? _queue;

    internal sealed class WalkQueue
    {
        private Task _tail = Task.CompletedTask;
        internal Task Reserve(Task completion) => Interlocked.Exchange(ref _tail, completion);

        internal OPClickableImpl? Pressed { get; set; }
    }

    private bool Admit(ClickableEventArgs e, WalkQueue queue)
    {
        var type = e.EventType;
        var locked = type == ClickableEventType.Pressed ? IsLocked :
            _blocked || (type == ClickableEventType.Clicked && IsLocked && !_pressed && !_trailingClick);
        if (!e.TryBeginClickableWalk(this, locked)) return false;

        if (type == ClickableEventType.Pressed)
        {
            _trailingClick = false;
            if (locked)
            {
                // A repeat can request an EUD activity indication, but owns no new work.
                if (!_pressed)
                {
                    _blocked = true;
                    _clicked = false;
                }
                OnPressed(e);
                return false;
            }

            if (queue.Pressed is { } previous && previous != this)
            {
                // A peer can replace a physical press. Do not invent a Released event.
                previous._pressed = false;
                previous._blocked = !previous._clicked;
                previous._trailingClick = false;
                previous._wdtLongPress?.Cancel();
            }
            queue.Pressed = this;
            _pressed = true;
            _clicked = _blocked = false;
            return true;
        }

        if (_blocked)
        {
            // Consume both native tails in either order, then permit a keyboard click.
            if (type == ClickableEventType.Released)
            {
                _trailingClick = !_clicked;
                _blocked = !_clicked;
                OnReleased(e);
            }
            else if (type == ClickableEventType.Clicked)
            {
                _clicked = true;
                _blocked = !_trailingClick;
                _trailingClick = false;
            }
            return false;
        }

        if (type == ClickableEventType.Released)
        {
            if (queue.Pressed == this) queue.Pressed = null;
            // Some native adapters deliver Clicked after Released, others before.
            _trailingClick = _pressed && !_clicked && !IsLongPress;
            _pressed = false;
        }
        else if (type == ClickableEventType.Clicked)
        {
            _trailingClick = false;
            if (locked)
            {
                // Keyboard and accessibility activation can arrive without a press.
                OnClicked(e);
                return false;
            }
            if (IsLongPress || (_pressed && _clicked))
            {
                e.Handled = true;
                return false;
            }
            _clicked = true;
        }
        return true;
    }
}
