# Build a command bar from your own enum

Want **Save** and **Cancel** on a command bar? Declare those actions once.
OnePage creates a button for each action and lets you handle both with one
command in shared .NET code. You can try the whole interaction in a console
app before you choose a UI framework.

## Try it in a console app

Install the portable package in your project.

```shell
dotnet add package IVSoftware.OnePage.Portable.Clickables --version 1.0.0-beta.0
```

Replace `Program.cs` with the following code. The enum at the end belongs to
your app. Add `SaveAs` there and the stack will include a third button.

```csharp
using System;
using System.Linq;
using IVSoftware.OnePage.Portable.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Mappable;

var stack = new OPClickableStackImpl();
await stack.Ready;
stack.Configure<EditorAction>();

stack.ItemClickedCommand = new OPCommand<ItemClickedCommandContext>(context =>
{
    if (context is null || context.EventArgs.EventType != ClickableEventType.Clicked)
        return;

    Console.WriteLine($"Clicked {context.Item.OnePageId}");
    context.EventArgs.Handled = true;
});

// Simulate the input that a native button would supply.
var save = stack.Buttons.Single(b => Equals(b.OnePageId, EditorAction.Save));
var click = new ClickableEventArgs(save, ClickableEventType.Clicked);
save.PerformClickableEvent(save, click);

enum EditorAction { Save, Cancel }
```

Run the app. You should see **Clicked Save**. The example finds Save by its
OnePage identity, so moving it in the enum won't change which action runs.

## Decide which input to handle

Despite its name, `ItemClickedCommand` also receives presses, long presses
and releases. The example filters for clicks so one gesture runs the action
once. You can assign any `ICommand` or subscribe to `stack.DescendantClickableEvent`
if you prefer events.

The stack passes the same `ItemClickedCommandContext` to `CanExecute` and,
if allowed, `Execute`. Its `Item` identifies the sender. Its `EventArgs` is
the original event, so you can set `Result` for the caller or set `Handled`
to stop the event from continuing to ancestor sinks. Leave it unhandled
when a parent should decide what to do.

## Size the same buttons for a vertical stack

Insert these lines after `stack.Configure<EditorAction>();` in the example.

```csharp
stack.Orientation = ClickableStackOrientation.Vertical;
stack.AutoRowHeight = 0.07;
stack.UpdateViewportHeight(800);
Console.WriteLine($"{stack.RowCount} rows, {stack.StackHeight:0.##} DIPs");
```

With Save and Cancel, this prints **2 rows, 112 DIPs**. Each row gets 7%
of the viewport height, or 56 device-independent pixels including spacing.
The horizontal layout uses one row for both buttons.

OnePage clamps each automatic row to 48–72 DIPs. Set `AutoRowHeight` to
`null` to leave sizing to the presenter. In a real app, the presenter
supplies the viewport height.

## Where to go next

Use `OPClickableStackImpl` for a visible group of actions or
`OPMenuDrawerImpl` for a menu that opens from an edge. Both receive input
from their descendant buttons. The portable library targets .NET Standard
2.0 and has no native UI dependency.

The implementations live in `IVSoftware.OnePage.Portable.Clickables`.
For shared contracts and command contexts, use
`IVSoftware.OnePage.Portable.Interface.Clickables`. Input event types live
in its `Events` namespace.
