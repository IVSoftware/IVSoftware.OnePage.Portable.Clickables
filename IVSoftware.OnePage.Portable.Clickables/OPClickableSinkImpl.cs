using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.Portable.Common.Exceptions;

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
            if (e.Visited.Add(owner))
            {
                var enabled = sender.OnePageId.GetOnePageAttribute<OnePageWalkSinksAttribute>()?.Enabled;
                if (enabled is not false || e.Visited.Count == 1)
                {
                    DescendantClickableEvent?.Invoke(sender, e);
                }
                if (enabled is false)
                {
                    e.Handled = true;
                }
            }
            else
            {
                owner.ThrowHard<InvalidOperationException>("CRITICAL FAULT: Unexpected Reentry");
            }
        }
    }
}
