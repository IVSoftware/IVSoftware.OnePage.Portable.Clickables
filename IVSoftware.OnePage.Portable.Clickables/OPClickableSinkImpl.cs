using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;

namespace IVSoftware.OnePage.Portable.Clickables
{
    /// <summary>
    /// Relays descendant input once per event while preserving its clickable sender.
    /// </summary>
    /// <remarks>
    /// The owner supplies visit identity and diagnostic context. The constructor handler and event subscribers
    /// receive the incoming clickable sender and the same args, including Caller and handling state.
    /// </remarks>
    public class OPClickableSinkImpl(IOnePageClickableSink owner, ClickableEventHandler handler)
        : IOnePageClickableSink
    {
        /// <summary>
        /// Relays descendant input without changing its sender or event arguments.
        /// </summary>
        public event ClickableEventHandler? DescendantClickableEvent = handler;

        /// <summary>
        /// Records the owner's first visit and reports reentry through the Common fault policy.
        /// </summary>
        /// <remarks>
        /// Overrides call base to retain owner visit tracking, reentry protection, and the standard relay.
        /// </remarks>
        public virtual void SinkClickableEvent(IOnePageClickable sender, ClickableEventArgs e)
        {
            if (e.OriginalOnePageId is null)
            {
                // A command can address this sink directly without initiating an ancestor walk.
                if (!e.TryBeginClickableWalk(sender)) return;
            }
            if (e.TryVisit(owner))
                DescendantClickableEvent?.Invoke(sender, e);
        }
    }
}
