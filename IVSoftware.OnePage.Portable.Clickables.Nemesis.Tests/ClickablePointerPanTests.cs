using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Mappable.Events;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.Portable.Xml.Linq.XBoundObject;

namespace IVSoftware.OnePage.Portable.Clickables.Nemesis.Tests;

/// <summary>
/// Exercises portable pointer and pan ownership through the existing input entry point.
/// </summary>
[TestClass]
public sealed class ClickablePointerPanTests
{
    [TestMethod]
    public async Task PointerNotificationsKeepThePayloadAndPublishStateBeforeSubscribersRun()
    {
        var source = new OPClickableImpl();
        var observed = new List<string>();
        var changes = new List<string?>();
        var payload = new OnePagePointerEventArgs
        {
            Position = new(10, 20), MouseButtons = OnePageMouseButtons.Right,
            Direction = OnePagePointerDirection.Up, NearEdges = OnePagePointerEdges.Top,
        };
        source.PropertyChanged += (_, e) => changes.Add(e.PropertyName);
        source.PointerEntered += (sender, e) => Observe("entered", sender, e);
        source.PointerMoved += (sender, e) => Observe("moved", sender, e);
        source.PointerProximityChanged += (sender, e) => Observe("proximity", sender, e);
        source.PointerExited += (sender, e) => Observe("exited", sender, e);

        foreach (var kind in new[] { ClickableEventType.PointerEntered, ClickableEventType.PointerMoved,
            ClickableEventType.PointerProximityChanged, ClickableEventType.PointerExited })
        {
            var input = new ClickableEventArgs(payload, kind);
            await source.PerformClickableEvent(new object(), input);
            Assert.AreSame(payload, input.NativeEventArgs);
        }

        Assert.AreEqual("entered:True > moved:True > proximity:True > exited:False", string.Join(" > ", observed));
        Assert.AreEqual("IsPointerOver > IsPointerOver", string.Join(" > ", changes));
        Assert.IsFalse(source.IsPanning);

        void Observe(string name, object? sender, OnePagePointerEventArgs e)
        {
            Assert.AreSame(source, sender);
            Assert.AreSame(payload, e);
            observed.Add($"{name}:{source.IsPointerOver}");
        }
    }

    [TestMethod]
    public async Task PanUsesThePressOriginAndTotalDisplacementEvenAfterExitAndRelease()
    {
        var source = new OPClickableImpl { LongPressDelay = TimeSpan.FromSeconds(30) };
        var frames = new List<OnePagePanEventArgs>();
        var states = new List<bool>();
        var initiatingButtons = OnePageMouseButtons.Left | OnePageMouseButtons.Middle;
        source.PanStarted += Observe;
        source.PanUpdated += Observe;
        source.PanCompleted += Observe;
        try
        {
            await source.PerformClickableEvent(this, new(new OnePagePointerEventArgs
            {
                Position = new(12, 18), MouseButtons = initiatingButtons,
            }, ClickableEventType.Pressed));
            await source.PerformClickableEvent(this, new(new OnePagePanEventArgs
            {
                GestureId = 7, Origin = new(900, 900), Position = new(15, 22), Delta = new(999, 999),
                MouseButtons = OnePageMouseButtons.Left,
            }, ClickableEventType.PanStarted));
            Assert.IsFalse(source.WDTLongPress.Running);

            await source.PerformClickableEvent(this, new(new OnePagePointerEventArgs(), ClickableEventType.PointerExited));
            Assert.IsTrue(source.IsPanning, "Leaving the hit rectangle must not release pan ownership.");
            await source.PerformClickableEvent(this, new(new OnePagePanEventArgs
            {
                GestureId = 7, Origin = new(-100, -100), Position = new(30, 11), Delta = new(1, 1),
                MouseButtons = OnePageMouseButtons.Right, NearEdges = OnePagePointerEdges.Top,
            }, ClickableEventType.PanUpdated));
            await source.PerformClickableEvent(this, new(ClickableEventType.Released));
            Assert.IsTrue(source.IsPanning, "The explicit terminal pan notification settles the gesture.");
            await source.PerformClickableEvent(this, new(new OnePagePanEventArgs
            {
                GestureId = 7, Position = new(17, 15), MouseButtons = OnePageMouseButtons.None,
            }, ClickableEventType.PanCompleted));

            Assert.HasCount(3, frames);
            CollectionAssert.AreEqual(new[] { true, true, false }, states);
            foreach (var frame in frames)
            {
                Assert.AreEqual(new OnePagePoint(12, 18), frame.Origin);
                Assert.AreEqual(initiatingButtons, frame.OriginMouseButtons);
            }
            Assert.AreEqual(new OnePagePoint(3, 4), frames[0].Delta);
            Assert.AreEqual(new OnePagePoint(18, -7), frames[1].Delta);
            Assert.AreEqual(new OnePagePoint(5, -3), frames[2].Delta);
            Assert.AreEqual(OnePagePointerDirection.Right | OnePagePointerDirection.Up, frames[1].Direction);
            Assert.AreEqual(OnePageMouseButtons.Right, frames[1].MouseButtons);
            Assert.AreEqual(OnePagePointerEdges.Top, frames[1].NearEdges);
            Assert.AreEqual(OnePageMouseButtons.None, frames[2].MouseButtons);
        }
        finally { source.WDTLongPress.Cancel(); }

        void Observe(object? sender, OnePagePanEventArgs e)
        {
            Assert.AreSame(source, sender);
            frames.Add(e);
            states.Add(source.IsPanning);
        }
    }

    [TestMethod]
    [DataRow(ClickableEventType.PanCompleted)]
    [DataRow(ClickableEventType.PanCanceled)]
    public async Task PanSuppressesClickAndLongPressUntilTheNextPress(ClickableEventType terminal)
    {
        var source = new OPClickableImpl { LongPressDelay = TimeSpan.FromSeconds(30) };
        var clicks = 0;
        var longPresses = 0;
        source.Clicked += (_, _) => clicks++;
        source.LongPressed += (_, _) => longPresses++;
        try
        {
            await source.PerformClickableEvent(this, new(ClickableEventType.Pressed));
            var frame = new OnePagePanEventArgs
            {
                GestureId = 8, Origin = new(2, 3), Position = new(6, 9),
                OriginMouseButtons = OnePageMouseButtons.Left,
            };
            await source.PerformClickableEvent(this, new(frame, ClickableEventType.PanStarted));
            Assert.IsFalse(source.WDTLongPress.Running);
            var longPress = new ClickableEventArgs(ClickableEventType.LongPressed);
            await source.PerformClickableEvent(this, longPress);
            await source.PerformClickableEvent(this, new(ClickableEventType.Released));
            await source.PerformClickableEvent(this, new(frame, terminal));
            var click = new ClickableEventArgs(ClickableEventType.Clicked);
            await source.PerformClickableEvent(this, click);
            Assert.IsTrue(click.Handled);
            Assert.IsTrue(longPress.Handled);
            Assert.AreEqual(0, clicks);
            Assert.AreEqual(0, longPresses);
            Assert.IsFalse(source.IsPanning);

            await source.PerformClickableEvent(this, new(ClickableEventType.Pressed));
            await source.PerformClickableEvent(this, new(ClickableEventType.Released));
            await source.PerformClickableEvent(this, new(ClickableEventType.Clicked));
            Assert.AreEqual(1, clicks);
        }
        finally { source.WDTLongPress.Cancel(); }
    }

    [TestMethod]
    public async Task SupersessionSettlesOnceAndStalePanInputCannotReviveTheGesture()
    {
        var source = new OPClickableImpl();
        var trace = new List<string>();
        source.PanStarted += (_, e) => trace.Add($"start:{e.GestureId}");
        source.PanCanceled += (_, e) => trace.Add($"cancel:{e.GestureId}");
        source.PanUpdated += (_, _) => Assert.Fail("The only updates supplied here are stale.");
        source.PanCompleted += (_, _) => Assert.Fail("The supplied completion belongs to a superseded gesture.");
        var first = new OnePagePanEventArgs { GestureId = 1, Origin = new(10, 10), Position = new(15, 20) };
        var second = new OnePagePanEventArgs { GestureId = 2, Origin = new(30, 40), Position = new(50, 60) };
        await source.PerformClickableEvent(this, new(first, ClickableEventType.PanStarted));
        await source.PerformClickableEvent(this, new(first, ClickableEventType.PanStarted));
        await source.PerformClickableEvent(this, new(second, ClickableEventType.PanUpdated));
        await source.PerformClickableEvent(this, new(second, ClickableEventType.PanStarted));
        await source.PerformClickableEvent(this, new(first, ClickableEventType.PanCompleted));
        Assert.IsTrue(source.IsPanning);
        await source.PerformClickableEvent(this, new(second, ClickableEventType.PanCanceled));
        await source.PerformClickableEvent(this, new(second, ClickableEventType.PanCanceled));
        await source.PerformClickableEvent(this, new(second, ClickableEventType.PanUpdated));
        Assert.AreEqual("start:1 > cancel:1 > start:2 > cancel:2", string.Join(" > ", trace));
        Assert.IsFalse(source.IsPanning);
    }

    [TestMethod]
    public async Task PanRoutingAwaitsTheSinkAndSharesTheNormalizedPayloadAndOriginalWrapper()
    {
        var source = new OPClickableSourceImpl();
        var input = new ClickableEventArgs(new OnePagePanEventArgs
        {
            GestureId = 10, Origin = new(3, 4), Position = new(12, 10), Delta = new(-1, -1),
        }, ClickableEventType.PanStarted);
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        OnePagePanEventArgs? observed = null;
        var sink = new AwaitingSink(async (sender, e) =>
        {
            if (e.EventType != ClickableEventType.PanStarted) return;
            Assert.AreSame(source, sender);
            Assert.AreSame(input, e);
            Assert.AreSame(observed, e.NativeEventArgs);
            Assert.AreEqual(new OnePagePoint(9, 6), observed!.Delta);
            e.Handled = true;
            entered.SetResult();
            await release.Task;
        });
        var parent = new XElement("parent");
        source.XOP.WithBoundOPID(source.OnePageId);
        source.PXOP = parent;
        parent.SetBoundAttributeValue(sink, "sink");
        source.PanStarted += (_, e) => observed = e;

        var dispatch = source.PerformClickableEvent(this, input);
        try
        {
            await entered.Task.WaitAsync(TimeSpan.FromSeconds(5));
            Assert.IsFalse(dispatch.IsCompleted);
            Assert.IsTrue(input.Handled);
        }
        finally
        {
            release.TrySetResult();
            await dispatch.WaitAsync(TimeSpan.FromSeconds(5));
            await source.PerformClickableEvent(this, new(observed!, ClickableEventType.PanCanceled));
        }
        Assert.AreSame(sink, input.Visited.Single());
    }

    [TestMethod]
    public async Task AwaitedCancellationCannotOverwriteANewerPressAndPan()
    {
        var source = new OPClickableSourceImpl { LongPressDelay = TimeSpan.FromSeconds(30) };
        var cancellationEntered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var releaseCancellation = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var sink = new AwaitingSink(async (_, e) =>
        {
            if (e.EventType == ClickableEventType.PanCanceled && e.NativeEventArgs is OnePagePanEventArgs { GestureId: 1 })
            {
                cancellationEntered.SetResult();
                await releaseCancellation.Task;
            }
        });
        var parent = new XElement("parent");
        source.XOP.WithBoundOPID(source.OnePageId);
        source.PXOP = parent;
        parent.SetBoundAttributeValue(sink, "sink");
        var starts = new List<long>();
        OnePagePanEventArgs? latest = null;
        source.PanStarted += (_, e) => { starts.Add(e.GestureId); latest = e; };
        await source.PerformClickableEvent(this, new(new OnePagePanEventArgs { GestureId = 1 }, ClickableEventType.PanStarted));
        var olderStart = source.PerformClickableEvent(this,
            new(new OnePagePanEventArgs { GestureId = 2 }, ClickableEventType.PanStarted));
        try
        {
            await cancellationEntered.Task.WaitAsync(TimeSpan.FromSeconds(5));
            Assert.IsFalse(olderStart.IsCompleted);
            await source.PerformClickableEvent(this, new(new OnePagePointerEventArgs
            {
                Position = new(100, 200), MouseButtons = OnePageMouseButtons.Left,
            }, ClickableEventType.Pressed));
            await source.PerformClickableEvent(this, new(new OnePagePanEventArgs
            {
                GestureId = 3, Position = new(110, 220),
            }, ClickableEventType.PanStarted));
            releaseCancellation.SetResult();
            await olderStart.WaitAsync(TimeSpan.FromSeconds(5));
            CollectionAssert.AreEqual(new long[] { 1, 3 }, starts);
            Assert.IsTrue(source.IsPanning);
            Assert.AreEqual(new OnePagePoint(100, 200), latest!.Origin);
            Assert.AreEqual(new OnePagePoint(10, 20), latest.Delta);
            await source.PerformClickableEvent(this, new(latest, ClickableEventType.PanCompleted));
        }
        finally
        {
            releaseCancellation.TrySetResult();
            await olderStart.WaitAsync(TimeSpan.FromSeconds(5));
            source.WDTLongPress.Cancel();
        }
    }

    [TestMethod]
    [DataRow(ClickableEventType.PointerMoved)]
    [DataRow(ClickableEventType.PanStarted)]
    public async Task IncorrectPayloadIsRejectedWithoutChangingInputState(ClickableEventType kind)
    {
        var source = new OPClickableImpl();
        await Assert.ThrowsAsync<ArgumentException>(() => source.PerformClickableEvent(this, new(kind)));
        Assert.IsFalse(source.IsPointerOver);
        Assert.IsFalse(source.IsPanning);
    }

    private sealed class AwaitingSink(Func<object, ClickableEventArgs, Task> work) : OPClickableSinkImpl
    {
        public override async Task SinkClickableEvent(object sender, ClickableEventArgs e)
        {
            await base.SinkClickableEvent(sender, e);
            await work(sender, e);
        }
    }
}
