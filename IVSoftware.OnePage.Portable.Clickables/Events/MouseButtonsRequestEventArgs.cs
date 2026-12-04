namespace IVSoftware.OnePage.Portable.Clickables.Events;

/// <summary>
/// Carries the platform's button flags for a synchronous request.
/// </summary>
public class MouseButtonsRequestEventArgs : EventArgs
{
    /// <summary>
    /// Receives current button flags; an unanswered request retains None.
    /// </summary>
    public OnePagePointerButton MouseButtons { get; set; }
}
