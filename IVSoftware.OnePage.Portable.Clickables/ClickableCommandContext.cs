using System;
using IVSoftware.OnePage.Portable.Clickables.Events;

namespace IVSoftware.OnePage.Portable.Clickables
{
    /// <summary>
    /// Carries a descendant clickable event's sender and original arguments into a command.
    /// </summary>
    public sealed class ClickableCommandContext
    {
        /// <summary>
        /// Retains the event payload for one command invocation without copying its arguments.
        /// </summary>
        public ClickableCommandContext(object? sender, ClickableEventArgs eventArgs)
        {
            Sender = sender;
            EventArgs = eventArgs ?? throw new ArgumentNullException(nameof(eventArgs));
        }

        /// <summary>
        /// Identifies the sender supplied by the descendant clickable event.
        /// </summary>
        public object? Sender { get; }

        /// <summary>
        /// Shares handling and result changes with the ongoing clickable dispatch.
        /// </summary>
        public ClickableEventArgs EventArgs { get; }
    }
}
