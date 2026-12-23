# IVSoftware.OnePage.Portable.Clickables

Define a set of OnePage buttons with an enum and handle their clicks, presses,
long presses, and releases in shared .NET code. Your UI framework draws the
buttons and supplies the input.

**1.0.0-beta.0** targets .NET Standard 2.0. The API may change before release.

```shell
dotnet add package IVSoftware.OnePage.Portable.Clickables --version 1.0.0-beta.0
```

## Handle a click

This console example creates two buttons and simulates a click on **Save**.

```csharp
using System;
using IVSoftware.OnePage.Portable.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;

var stack = new OPClickableStackImpl();
stack.Configure<EditorAction>();
stack.DescendantClickableEvent += (sender, e) =>
{
    if (e.EventType == ClickableEventType.Clicked && sender is OPButtonImpl button)
        Console.WriteLine(button.OnePageId);
};

var save = stack.Buttons[0];
save.PerformClickableEvent(save, new ClickableEventArgs(save, ClickableEventType.Clicked));

enum EditorAction { Save, Cancel }
```

The handler prints `Save`. Set `e.Handled = true` to stop the event from
reaching parent handlers.
