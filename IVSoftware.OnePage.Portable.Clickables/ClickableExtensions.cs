using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;

namespace IVSoftware.OnePage.Portable;

/// <summary>
/// Routes portable clickable input through the existing model-bound sinks.
/// </summary>
internal static class ClickableExtensions
{
    /// <summary>
    /// Routes a clickable event through XML ancestry until a sink handles it.
    /// </summary>
    internal static async Task WalkSinksAsync(
        this IOnePageClickableSource source,
        ClickableEventArgs e)
    {
        foreach (XElement ancestor in source.XOP.AncestorsAndSelf())
        {
            if (ancestor.To<IOnePageClickableSink>() is { } sink)
            {
                await sink.SinkClickableEvent(source, e);
                if (e.Handled)
                {
                    break;
                }
            }
        }
    }
}
