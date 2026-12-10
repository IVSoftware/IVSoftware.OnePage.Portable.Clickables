using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.OnePage.Portable.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Mappable.Events;
using IVSoftware.OnePage.Portable.Clickables.Events;
using IVSoftware.OnePage.Portable.Mappable.PCI;
using System.Windows.Input;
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
        void PerformClickableEvent(IOnePageClickable sender, ClickableEventArgs e);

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
        /// <summary>
        /// Allows composition owners to hide the retained button.
        /// </summary>
        bool IsVisible { get; set; }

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
        void SinkClickableEvent(IOnePageClickable sender, ClickableEventArgs e);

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
        /// Handles descendant input through a command owned and executed by the portable stack.
        /// </summary>
        /// <remarks>
        /// Null disables command execution. Each event passes one ClickableCommandContext
        /// to CanExecute and Execute, retaining the sender and original event arguments.
        /// The command chooses which event types to handle. Handled or Result on the
        /// original arguments can stop traversal before ancestor sinks are reached.
        /// </remarks>
        ICommand? ItemClickedCommand { get; set; }

        /// <summary>
        /// Specifies whether clickables occupy one horizontal row or one vertical column.
        /// </summary>
        /// <remarks>
        /// The portable stack owns orientation; the platform peer projects that layout.
        /// Horizontal is the default. Vertical gives each clickable its own row.
        /// AutoRowHeight applies independently to each row; additional rows increase
        /// total stack height without dividing the requested height among them.
        /// </remarks>
        ClickableStackOrientation Orientation { get; set; }

        /// <summary>
        /// Overrides each visible row's height with a viewport fraction; null leaves styling in control.
        /// </summary>
        /// <remarks>
        /// The height of each row when visible, regardless of the number of rows.
        /// A value of 0.07 requests seven percent of the viewport, clamped to 48–72 DIPs
        /// per complete row including spacing. Row count does not divide this height.
        /// There is no direct native XAML counterpart: a control's HeightRequest
        /// describes its total height rather than the height of each row.
        /// </remarks>
        double? AutoRowHeight { get; set; }
    }
}
