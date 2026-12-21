using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.Portable.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Clickables.Nemesis.Tests;

/// <summary>
/// Verifies that stack orientation owns compact mode before configuration and across retained presentation changes.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
/// </remarks>
[TestClass]
public sealed class Nemesis_StackPresentationTests
{
    [TestMethod]
    public void OrientationDeterminesCompactModeForInitialRetainedAndReplacementButtons()
    {
        var stack = new OPClickableStackImpl();
        stack.Configure<Primary>();
        var retained = stack.Buttons.ToArray();
        var actual = new List<string> { Snapshot(stack) };
        var published = new List<string>();
        stack.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(stack.Orientation))
            {
                published.Add(Snapshot(stack));
            }
        };

        stack.Orientation = ClickableStackOrientation.Vertical;
        stack.Orientation = ClickableStackOrientation.Vertical;
        stack.Configure<Primary>();
        actual.Add(Snapshot(stack));
        Assert.AreSame(retained[0], stack.Buttons[0]);
        Assert.AreSame(retained[1], stack.Buttons[1]);

        stack.Configure<Replacement>();
        actual.Add(Snapshot(stack));
        Assert.AreNotSame(retained[0], stack.Buttons[0]);
        stack.Orientation = ClickableStackOrientation.Horizontal;
        actual.Add(Snapshot(stack));

        var initiallyVertical = new OPClickableStackImpl { Orientation = ClickableStackOrientation.Vertical };
        initiallyVertical.Configure<Primary>();
        actual.Add(Snapshot(initiallyVertical));

        const string expected = """
            Horizontal: Apply=True, Cancel=True
            Vertical: Apply=False, Cancel=False
            Vertical: Close=False
            Horizontal: Close=True
            Vertical: Apply=False, Cancel=False
            """;
        Assert.AreEqual(expected.ReplaceLineEndings("\n"), string.Join("\n", actual));
        const string expectedPublished = """
            Vertical: Apply=False, Cancel=False
            Horizontal: Close=True
            """;
        Assert.AreEqual(expectedPublished.ReplaceLineEndings("\n"), string.Join("\n", published));
    }

    private static string Snapshot(OPClickableStackImpl stack) =>
        $"{stack.Orientation}: {string.Join(", ", stack.Buttons.Select(button => $"{button.OnePageId}={button.WidthTracksHeight}"))}";

    [DualKeyLookupIgnore]
    private enum Primary { Apply, Cancel }

    [DualKeyLookupIgnore]
    private enum Replacement { Close }
}
