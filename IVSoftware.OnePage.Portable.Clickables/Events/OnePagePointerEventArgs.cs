namespace IVSoftware.OnePage.Portable.Clickables.Events;

/// <summary>
/// Carries a pointer observation and its sampled button state.
/// </summary>
public class OnePagePointerEventArgs : EventArgs
{
    public OPPoint Position { get; init; }
    public OnePagePointerButton MouseButtons { get; init; }

    /// <summary>
    /// Reports movement direction for this pointer observation.
    /// </summary>
    public OnePagePointerDirection Direction { get; init; }

    /// <summary>
    /// Identifies edges within the configured proximity threshold.
    /// </summary>
    public OnePagePointerEdge NearEdges { get; init; }
}
