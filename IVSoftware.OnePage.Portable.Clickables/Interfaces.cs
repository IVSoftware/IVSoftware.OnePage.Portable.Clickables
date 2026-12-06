using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.OnePage.Portable.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Mappable.Events;
using IVSoftware.OnePage.Portable.Clickables.Events;
using IVSoftware.OnePage.Portable.Mappable.PCI;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Clickables
{
    public interface IOnePageClickable 
        : IOnePageMappable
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
    public interface IOnePageButton
        : IOnePageMappable
        , IOnePageClickable
    {
        Enum? Glyph { get; set; }

        bool WidthTracksHeight { get; set; }
    }

    /// <summary>
    /// Acts as a clickable sink, optionally intercepting or reacting to click
    /// events bubbling up from XML-bound OnePageClickable descendants.
    /// </summary>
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
    /// <summary>
    /// Represents a dynamically configurable stack of clickable event sources.
    /// </summary>
    /// <remarks>
    /// The stack can be reconfigured at any time using the ConfigureStack methods, which define the active enum type
    /// used to construct the clickable sources. An optional modal result sink may be provided to override the default
    /// ancestry-based routing behavior.
    /// </remarks>
    public interface IOnePageClickableStack
        : IOnePageMappable
        , IOnePageConfigurable
        , IOnePageClickableSink
    {
        /// <summary>
        /// Has a value when the respective Row or Column 
        /// config contains ALL values of T and ONLY values of T.
        /// </summary>
        Type? StackConfig { get; }

        /// <summary>
        /// Overrides row sizing with a viewport fraction, or leaves styling in control when null.
        /// </summary>
        double? AutoRowHeight { get; set; }
    }
}
