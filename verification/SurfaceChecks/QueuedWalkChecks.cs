using IVSoftware.OnePage.Portable.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using static IVSoftware.OnePage.Portable.Interface.Clickables.Events.ClickableEventType;

internal static class QueuedWalkChecks
{
    private enum Group
    {
        [OnePageRadio(raiseReselection: true)] Standard,
        [OnePageRadio(RadioBehavior.Hybrid)] Hybrid
    }

    private enum Id
    {
        [OnePageGroup(Group.Standard)] Mars,
        [OnePageGroup(Group.Standard)] Uranus,
        [OnePageGroup(Group.Hybrid)] Third,
        [OnePageGroup(Group.Hybrid)] Fourth
    }

    private static ClickableEventArgs Send(OPButtonImpl source, ClickableEventType kind, Action? command = null)
    {
        var e = new ClickableEventArgs(source, kind);
        source.PerformClickableEvent(source, e, command);
        return e;
    }

    private static TaskCompletionSource<bool> Gate() => new(TaskCreationOptions.RunContinuationsAsynchronously);

    public static async Task RunAsync(Action<bool> check)
    {
        var stack = new OPClickableStackImpl();
        stack.Configure<Id>();
        var buttons = stack.Buttons.ToDictionary(b => (Id)b.OnePageId);
        var mars = buttons[Id.Mars];
        var uranus = buttons[Id.Uranus];
        var third = buttons[Id.Third];
        check(mars.XOP.Attribute("group") != null && third.XOP.Attribute("radio") != null);
        var first = Gate();
        var second = Gate();
        var started = Gate();
        var steps = new List<string>();
        var rawPress = 0;
        var releases = 0;
        var registered = 0;
        mars.Pressed += (_,args) => { if (((ClickableEventArgs)args).Locked) rawPress++; };
        mars.Released += (_,_) => releases++;
        uranus.Clicked += (_,args) =>
        {
            steps.Add("raw");
            _ = ((ClickableEventArgs)args).RunAsync(() =>
            {
                registered++;
                return Task.CompletedTask;
            });
        };
        stack.DescendantClickableEvent += (sender, e) =>
        {
            if (e.EventType != Clicked) return;
            if (ReferenceEquals(sender, mars))
            {
                steps.Add("Mars");
                _ = e.RunAsync(() => first.Task);
            }
            else if (ReferenceEquals(sender, uranus))
            {
                steps.Add("Uranus");
                started.TrySetResult(true);
                _ = e.RunAsync(() => second.Task);
            }
        };

        await Send(mars, Pressed);
        check(mars.IsLocked && !uranus.IsLocked);
        var a = Send(mars, Clicked, () => steps.Add("Mars default"));
        check(!a.GetAwaiter().IsCompleted && mars.IsChecked == true);
        // Peer press ends the physical hold without inventing a release.
        var bPress = Send(uranus, Pressed);
        check(!mars.WDTLongPressed.Running && releases == 0);
        var b = Send(uranus, Clicked, () => steps.Add("Uranus default"));
        var bRelease = Send(uranus, Released);
        check(!uranus.WDTLongPressed.Running && !bPress.GetAwaiter().IsCompleted);
        check(mars.IsLocked && uranus.IsLocked && !third.IsLocked);
        check(mars.IsChecked == false && uranus.IsChecked == true);
        check(registered == 0 && string.Join(",", steps) == "Mars,raw");
        var busy = Send(mars, Pressed);
        check(busy.Reselected && busy.Locked && rawPress == 1 && !mars.WDTLongPressed.Running);
        check(!Send(mars, Clicked).CanExecuteDefault);
        await Send(mars, Released);
        check(mars.IsChecked == false && uranus.IsChecked == true && mars.IsLocked);

        await Send(third, Clicked);
        check(third.IsChecked == true && !third.IsLocked);
        await Send(third, Clicked);
        check(third.IsChecked == false && uranus.IsChecked == true);

        first.SetResult(true);
        await a;
        await started.Task.WaitAsync(TimeSpan.FromSeconds(3));
        check(!mars.IsLocked && uranus.IsLocked && registered == 1);
        check(string.Join(",", steps) == "Mars,raw,Mars default,Uranus");
        // Mars is eligible again, even though Uranus still owns the head of the queue.
        var again = Send(mars, Pressed);
        var upAgain = Send(mars, Released);
        var queuedAgain = Send(mars, Clicked, () => steps.Add("Mars again"));
        check(!again.Locked && mars.IsLocked && uranus.IsLocked && !queuedAgain.GetAwaiter().IsCompleted);
        check(mars.IsChecked == true && uranus.IsChecked == false && steps.Last() == "Uranus");
        second.SetResult(true);
        await b;
        await bRelease;
        await again;
        await upAgain;
        await queuedAgain;
        check(!uranus.IsLocked && !mars.IsLocked &&
            string.Join(",", steps) == "Mars,raw,Mars default,Uranus,Uranus default,Mars,Mars again");

        // The WDT and raw release continue while the press sink is suspended.
        var held = new OPButtonImpl { LongPressDelay = TimeSpan.FromMilliseconds(250) };
        var peer = new OPClickableStackImpl();
        held.XOP.SetBoundAttributeValue(peer, "observer");
        var delay = Gate();
        var hold = Gate();
        var up = false;
        var phases = new List<ClickableEventType>();
        held.LongPressed += (_,_) => hold.TrySetResult(true);
        held.Released += (_,_) => up = true;
        peer.DescendantClickableEvent += (_,e) =>
        {
            phases.Add(e.EventType);
            if (e.EventType == Pressed) _ = e.RunAsync(() => delay.Task);
        };
        var down = Send(held, Pressed);
        await hold.Task.WaitAsync(TimeSpan.FromSeconds(2));
        var release = Send(held, Released);
        check(up && held.IsLongPress && !held.WDTLongPressed.Running && held.IsLocked);
        check(!Send(held, Clicked).CanExecuteDefault && phases.SequenceEqual([Pressed]));
        delay.SetResult(true);
        await down;
        await release;
        check(!held.IsLocked && phases.SequenceEqual([Pressed, LongPressed, Released]));

        // Wait for all work at the current sink before visiting the next one.
        var button = new OPButtonImpl();
        var sink = new OPClickableStackImpl();
        var next = new OPClickableStackImpl();
        button.XOP.SetBoundAttributeValue(sink, "first");
        button.XOP.SetBoundAttributeValue(next, "second");
        var one = Gate();
        var two = Gate();
        var calls = 0;
        var defaults = 0;
        sink.DescendantClickableEvent += (_,e) =>
        {
            _ = e.RunAsync(() => one.Task);
            _ = e.RunAsync(async () => { await two.Task; e.Cancel = true; });
        };
        next.DescendantClickableEvent += (_,_) => calls++;
        var click = Send(button, Clicked, () => defaults++);
        one.SetResult(true);
        check(button.IsLocked && !click.GetAwaiter().IsCompleted);
        two.SetResult(true);
        await click;
        check(!button.IsLocked && calls == 0 && defaults == 0 && click.Cancel);

        var failure = Gate();
        var faulted = new OPButtonImpl();
        faulted.Pressed += (_,args) => ((ClickableEventArgs)args).RunAsync(() => failure.Task);
        var failed = Send(faulted, Pressed);
        var afterFailure = Send(faulted, Released);
        failure.SetException(new InvalidOperationException("fixture"));
        try { await failed; check(false); }
        catch (InvalidOperationException ex) when (ex.Message == "fixture") { check(true); }
        await afterFailure;
        check(!faulted.IsLocked);

        // A canceled turn cannot run the default or leave the next press locked.
        var canceled = new OPButtonImpl();
        canceled.Clicked += (_, args) => ((ClickableEventArgs)args).RunAsync(
            () => Task.FromCanceled(new CancellationToken(true)));
        try { await Send(canceled, Clicked, () => defaults++); check(false); }
        catch (OperationCanceledException) { check(!canceled.IsLocked && defaults == 0); }

        var rawFailure = new OPButtonImpl();
        rawFailure.Pressed += (_, _) => throw new InvalidOperationException("raw");
        try { _ = Send(rawFailure, Pressed); check(false); }
        catch (InvalidOperationException ex) when (ex.Message == "raw")
        {
            check(!rawFailure.IsLocked && !rawFailure.WDTLongPressed.Running);
        }

        // A real second of deferred work must not delay raw feedback or duplicate work.
        var timed = new OPButtonImpl();
        var work = 0;
        var repeats = 0;
        var ups = 0;
        timed.Pressed += (_,e) =>
        {
            if (e is ClickableEventArgs { Locked: true } repeat)
            {
                repeats++;
                _ = repeat.RunAsync(() => { work++; return Task.CompletedTask; });
            }
        };
        timed.Released += (_,_) => ups++;
        timed.Clicked += (_,e) => ((ClickableEventArgs)e).RunAsync(async () =>
        {
            work++;
            await Task.Delay(1000);
        });
        await Send(timed, Pressed);
        var watch = System.Diagnostics.Stopwatch.StartNew();
        var original = Send(timed, Clicked);
        var finalRelease = Send(timed, Released);
        for (int n = 0; n < 4; n++)
        {
            _ = Send(timed, Pressed);
            _ = Send(timed, n % 2 == 0 ? Clicked : Released);
            _ = Send(timed, n % 2 == 0 ? Released : Clicked);
        }
        var feedback = watch.ElapsedMilliseconds;
        check(ups == 5 && repeats == 4 && work == 1 && !original.GetAwaiter().IsCompleted);
        await original;
        await finalRelease;
        check(!timed.IsLocked);
        Console.WriteLine($"Five raw releases in {feedback} ms, four locked reselections, one job in {watch.ElapsedMilliseconds} ms.");
        await Send(timed, Clicked);
        check(work == 2 && !timed.IsLocked);
    }
}
