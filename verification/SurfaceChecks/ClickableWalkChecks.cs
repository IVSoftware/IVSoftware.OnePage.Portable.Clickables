using IVSoftware.OnePage.Portable.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Events;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System.Xml.Linq;

internal static class ClickableWalkChecks
{
    // Each routing case intentionally reuses the same declarations in isolation.
    [DualKeyLookupIgnore, OnePageWalkSinks(WalkScope.Local)]
    private enum Id
    {
        Local,
        [OnePageWalkSinks(WalkScope.Self)] Self,
        [OnePageWalkSinks] Full
    }

    public static async Task RunAsync(Action<bool> check)
    {
        void Deliver(Id id, string expected, WalkResponse response = WalkResponse.Terminal,
            bool cancel = false, bool handle = false, bool enabled = true)
        {
            var button = new OPButtonImpl { OnePageId = id, IsOnePageClickableSource = enabled };
            var parent = new XElement("parent", button.XOP);
            var e = new ClickableEventArgs(button, null, ClickableEventType.Clicked, response, response);
            var trace = new List<string>();
            button.Clicked += (sender, args) =>
            {
                check(ReferenceEquals(button, sender) && ReferenceEquals(e, args));
                check(Equals(id, e.OriginalOnePageId));
                trace.Add("self");
                e.Handled = handle;
            };
            var peer = new OPClickableStackImpl();
            var next = new OPClickableStackImpl();
            var ancestor = new OPClickableStackImpl();
            var commands = 0;
            ancestor.ItemClickedCommand = new OPCommand(() => commands++);
            button.XOP.SetBoundAttributeValue(peer, "peer");
            button.XOP.SetBoundAttributeValue(next, "next");
            parent.SetBoundAttributeValue(ancestor, "outer");
            peer.DescendantClickableEvent += (sender, args) =>
            {
                check(ReferenceEquals(button, sender) && ReferenceEquals(e, args));
                trace.Add("peer");
                args.Cancel = cancel;
                parent.Attribute("outer")!.Remove();
            };
            next.DescendantClickableEvent += (_, _) => trace.Add("next");
            ancestor.DescendantClickableEvent += (_, _) => trace.Add("ancestor");
            button.PerformClickableEvent(button, e);
            check(string.Join(" ", trace) == expected);
            check(e.Visited.Count == trace.Count - 1);
            check(commands == (trace.Contains("ancestor") && !(handle || cancel) ? 1 : 0));
        }

        Deliver(Id.Self, "self");
        Deliver(Id.Local, "self peer next");
        Deliver(Id.Full, "self peer next ancestor");
        Deliver(Id.Full, "self", enabled: false);
        Deliver(Id.Full, "self", handle: true);
        Deliver(Id.Full, "self peer", cancel: true);
        Deliver(Id.Full, "self peer next ancestor", WalkResponse.ContinueWalk, cancel: true, handle: true);
        Deliver(Id.Full, "self peer next ancestor", WalkResponse.ContinueWalk, cancel: true);
        Deliver(Id.Full, "self peer next ancestor", WalkResponse.ContinueWalk, handle: true);

        var duplicate = new OPButtonImpl { OnePageId = Id.Full };
        var repeatedSink = new OPClickableStackImpl();
        var root = new XElement("root", duplicate.XOP);
        duplicate.XOP.SetBoundAttributeValue(repeatedSink, "sink");
        root.SetBoundAttributeValue(repeatedSink, "sink");
        var relays = 0;
        repeatedSink.DescendantClickableEvent += (_, _) => relays++;
        try
        {
            duplicate.PerformClickableEvent(duplicate, new ClickableEventArgs(duplicate, ClickableEventType.Clicked));
            check(false);
        }
        catch (InvalidOperationException ex) when (ex.Message == "CRITICAL FAULT: Unexpected Reentry")
        {
            check(relays == 1);
        }

        var source = new OPButtonImpl { OnePageId = Id.Self };
        var sink = new OPClickableStackImpl();
        var direct = new ClickableEventArgs(source, ClickableEventType.Clicked);
        sink.SinkClickableEvent(source, direct);
        check(Equals(Id.Self, direct.OriginalOnePageId) && direct.Scope == WalkScope.Self);
        check(ReferenceEquals(direct.Visited.Single(), sink));
        try
        {
            sink.SinkClickableEvent(source, direct);
            check(false);
        }
        catch (InvalidOperationException ex) when (ex.Message == "CRITICAL FAULT: Unexpected Reentry")
        {
            check(direct.Visited.Count == 1);
        }

        // Let the portable watchdog originate the hold. Its trailing click must
        // stay consumed through release, then a fresh press must reset it.
        var held = new OPButtonImpl { OnePageId = Id.Full };
        var observer = new OPClickableStackImpl();
        held.XOP.SetBoundAttributeValue(observer, "observer");
        var completion = new TaskCompletionSource<ClickableEventArgs>(TaskCreationOptions.RunContinuationsAsynchronously);
        ClickableEventArgs? localHold = null;
        var clicks = 0;
        held.LongPressed += (_, args) => localHold = args;
        held.Clicked += (_, _) => clicks++;
        observer.DescendantClickableEvent += (_, args) =>
        {
            if (args.EventType == ClickableEventType.LongPressed)
                completion.TrySetResult(args);
        };
        ClickableEventArgs Send(ClickableEventType type)
        {
            var args = new ClickableEventArgs(held, type);
            held.PerformClickableEvent(held, args);
            return args;
        }
        await Send(ClickableEventType.Pressed);
        var propagated = await completion.Task.WaitAsync(TimeSpan.FromSeconds(5));
        check(ReferenceEquals(localHold, propagated) && held.IsLongPress);
        await Send(ClickableEventType.Released);
        check(!Send(ClickableEventType.Clicked).CanExecuteDefault && clicks == 0);
        await Send(ClickableEventType.Pressed);
        await Send(ClickableEventType.Released);
        check(Send(ClickableEventType.Clicked).CanExecuteDefault && clicks == 1);
    }
}
