using IVSoftware.OnePage.Portable.Attributes;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.PCI;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable
{
    [OnePageDerivedType(false)]
    public interface IOnePageClickable : IOnePageMappable
    {
        event EventHandler? Clicked;
        event EventHandler? Pressed;
        event EventHandler<ClickableEventArgs>? LongPressed;
        event EventHandler? Released;
        TimeSpan LongPressDelay { get; set; }

        /// <summary>
        /// Dispatches clickable input through its source and sinks.
        /// </summary>
        /// <remarks>
        /// Dispatch runs synchronously. ClickableEventArgs carries handling state and
        /// results and can track asynchronous work registered by a handler.
        /// Pointer event kinds carry OnePagePointerEventArgs in NativeEventArgs;
        /// pan event kinds carry OnePagePanEventArgs. A pointer payload on Pressed
        /// captures the original position and buttons before pan recognition.
        /// Otherwise PanStarted supplies Origin and OriginMouseButtons.
        /// </remarks>
        void PerformClickableEvent(object? sender, ClickableEventArgs e);

        bool IsLongPress { get; }

        bool IsOnePageClickableSource { get; set; }

        PCIAuthorityDictionary PCIAuthorities { get; }
    }

    /// <summary>
    /// Describes the portable behavior shared by OnePage button peers.
    /// </summary>
    public interface IOnePageButton : IOnePageClickable
    {
        Enum? Glyph { get; set; }

        bool WidthTracksHeight { get; set; }
    }

    /// <summary>
    /// Acts as a clickable sink, optionally intercepting or reacting to click
    /// events bubbling up from XML-bound OnePageClickable descendants.
    /// </summary>
    [OnePageDerivedType(false)]
    public interface IOnePageClickableSink
    {
        /// <summary>
        /// Processes descendant input and awaits any flow this sink owns.
        /// </summary>
        /// <remarks>
        /// Claim input with Handled before awaiting owned work. Await the complete
        /// flow, including intermediate modal results, before returning. The flow
        /// owns asynchronous settlement; setting Result or Handled is not a
        /// completion signal. Expected cancellation and supersession settle normally.
        ///
        /// The sink records itself with e.Visited.Add(this). On the first visit,
        /// raise DescendantClickableEvent with this sink as sender and the same args.
        /// On reentry, use Common's this.ThrowHard&lt;InvalidOperationException&gt;
        /// with "CRITICAL FAULT: Unexpected Reentry" instead of notifying again.
        /// Preserve the if/else decision tree; avoid early returns unless strictly necessary.
        /// </remarks>
        void SinkClickableEvent(object sender, ClickableEventArgs e);

        /// <summary>
        /// Relays descendant input once per event, with this sink as sender and the same args.
        /// </summary>
        event EventHandler<ClickableEventArgs>? DescendantClickableEvent;
    }

    public interface IClickableStack : IOnePageConfigurable
    { }

}
