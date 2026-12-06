using System;
using IVSoftware.OnePage.Portable.Clickables.Events;

namespace IVSoftware.OnePage.Portable.Clickables
{
    /// <summary>
    /// Carries a descendant clickable event's sender and original arguments into a command.
    /// </summary>
    public sealed class ItemClickedCommandContext
    {
        /// <summary>
        /// Retains the event payload for one command invocation without copying its arguments.
        /// </summary>
        public ItemClickedCommandContext(IOnePageClickable sender, ClickableEventArgs eventArgs)
        {
            Item = sender;
            EventArgs = eventArgs ?? throw new ArgumentNullException(nameof(eventArgs));
        }

        /// <summary>
        /// Identifies the sender supplied by the descendant clickable event.
        /// </summary>
        public IOnePageClickable Item { get; }

        /// <summary>
        /// Shares handling and result changes with the ongoing clickable dispatch.
        /// </summary>
        public ClickableEventArgs EventArgs { get; }
        public bool Handled
        {
            get => EventArgs.Handled;
            set => EventArgs.Handled = value;
        }

        public ClickableEventType EventType => EventArgs.EventType;
    }
}
