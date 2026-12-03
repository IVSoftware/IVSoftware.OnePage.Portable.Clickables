using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Events
{
    public enum ClickableEventType
    {
        Pressed,
        Clicked,
        LongPressed,
        Released,
        PointerEntered,
        PointerMoved,
        PointerExited,
        PointerProximityChanged,
        PanStarted,
        PanUpdated,
        PanCompleted,
        PanCanceled,
    }

    [Flags]
    public enum OnePageModifier
    {
        Shift = 0x100000,
        Control = 0x200000,
        Alt = 0x40000,
    }

    /// <summary>
    /// Carries timing-agnostic clickable input, handling state, and a flow-defined result.
    /// </summary>
    /// <remarks>
    /// The owning flow owns asynchronous completion, including intermediate modal
    /// interactions. Source and sink implementations await that flow through their
    /// returned Tasks; these args own no TaskCompletionSource or completion signal.
    /// Setting Result or Handled describes the input but does not complete the flow.
    /// </remarks>
    public class ClickableEventArgs : EventArgs
    {
        public ClickableEventArgs(ClickableEventType eventType)
            : this(Empty, eventType) { }

        public ClickableEventArgs(EventArgs nativeEventArgs, ClickableEventType eventType)
        {
            NativeEventArgs = nativeEventArgs;
            EventType = eventType;
        }

        public ClickableEventType EventType { get; }

        /// <summary>
        /// Retains the input payload, normalized by the portable owner for pan notifications.
        /// </summary>
        public EventArgs NativeEventArgs { get; internal set; }

        /// <summary>
        /// Gets or sets the flow-defined result; a result implies handled input.
        /// </summary>
        public Enum? Result { get; set; }

        /// <summary>
        /// Gets whether input is explicitly handled or has a result, or sets explicit handling.
        /// </summary>
        public bool Handled
        {
            get => _handled || Result is not null;
            set => _handled = value;
        }
        private bool _handled;

        /// <summary>
        /// Records sink-owned visit membership for this event, without visit order.
        /// </summary>
        /// <remarks>
        /// Each participating sink adds itself before raising DescendantClickableEvent.
        /// A repeated visit is a reentry fault reported through Common.ThrowHard.
        /// The standard sink walker neither populates nor consults this set.
        /// </remarks>
        public HashSet<IOnePageClickableSink> Visited { get; } = new();

        private SemaphoreSlim _sslim = new(1, 1);

        
    }
}
