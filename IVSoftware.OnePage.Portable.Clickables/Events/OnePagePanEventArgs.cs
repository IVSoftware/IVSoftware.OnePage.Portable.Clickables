namespace IVSoftware.OnePage.Portable.Clickables.Events;

/// <summary>
/// Carries one observation of a continuous gesture owned from press through settlement.
/// </summary>
/// <remarks>
/// - Origin and Position use the same stable logical coordinate space.
/// - Origin remains the initiating press position throughout the gesture.
/// - Delta equals Position minus Origin, never the preceding move's displacement.
/// - Direction describes total displacement from Origin.
/// - A recognized pan suppresses Clicked for that interaction.
/// - Leaving the control does not end the pan.
/// - Every started pan ends with PanCompleted or PanCanceled.
/// </remarks>
public class OnePagePanEventArgs : OnePagePointerEventArgs
{
    /// <summary>
    /// Identifies the gesture across its lifecycle notifications.
    /// </summary>
    public long GestureId { get; init; }

    /// <summary>
    /// Retains the position captured at the initiating press.
    /// </summary>
    public OPPoint Origin { get; init; }

    /// <summary>
    /// Reports total displacement from Origin to Position.
    /// </summary>
    public OPPoint Delta { get; init; }

    /// <summary>
    /// Retains the initiating button flags after current buttons have changed.
    /// </summary>
    public OnePagePointerButton OriginMouseButtons { get; init; }
}
