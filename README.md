# OnePage Clickables

Which of these buttons would you put on your page?

![Four command bars with icons above or below their captions, followed by Apply and Cancel with icons on the left or right](https://raw.githubusercontent.com/IVSoftware/IVSoftware.OnePage.Portable.Clickables/master/IVSoftware.OnePage.Portable.Clickables/img/clickable-styles.png)

The first four rows are the same four actions. The last two stacks put the same pair of actions side by side for comparison. These are captures from the OnePage MAUI demo on Windows. This package supplies the portable .NET behavior behind them.

## Start with one button

Try a short click on **More** to open a menu, or give a long press a different job. `OPButtonImpl` detects long presses for you. Set `LongPressDelay` to tune the timing.

A button can also pass input up the OnePage XML model. Each ancestor that implements `IOnePageClickableSink` gets a chance to handle it. Set `Handled` when the action is complete, or leave it clear for the next sink.

## Build a horizontal command bar

Declare the actions in your own app. Each member names a button. The glyph provider supplies the artwork.

```csharp
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using Icon = IVSoftware.OnePage.Portable.Interface.Mappable.Enums.StdOnePageIcons;

[OnePageVButtonAppearance(OnePageVButtonAppearance.GlyphPlusText)]
public enum EditorActions
{
    [OnePageGlyph<Icon>(Icon.Add)] Add,
    [OnePageGlyph<Icon>(Icon.Edit)] Edit,
    [OnePageGlyph<Icon>(Icon.Delete)] Delete,
    [OnePageGlyph<Icon>(Icon.EllipsisHorizontal)] More
}
```

The **V** describes the vertical arrangement **inside** each button. The stack runs horizontally. Add `GlyphOnBottom` to move the icon below the caption, `Link` to remove the button frame, or both for the fourth row.

### Try it in a console app

Install `IVSoftware.OnePage.Portable.Clickables` and save the enum above in `EditorActions.cs`. Put this in `Program.cs`.

```csharp
using System;
using System.Linq;
using IVSoftware.OnePage.Portable.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Mappable;

var bar = new OPClickableStackImpl();
await bar.Ready;
bar.Configure<EditorActions>();

bar.ItemClickedCommand = new OPCommand<ItemClickedCommandContext>(context =>
{
    if (context?.EventArgs.EventType != ClickableEventType.Clicked)
        return;

    Console.WriteLine($"Clicked {context.Item.OnePageId}");
    context.EventArgs.Handled = true;
});

// Supply the click a native button would ordinarily send.
var add = bar.Buttons.Single(b => Equals(b.OnePageId, EditorActions.Add));
add.PerformClickableEvent(add, new ClickableEventArgs(add, ClickableEventType.Clicked));
```

The console prints **Clicked Add**. The command filters for clicks because it also receives presses, long presses and releases. Use `context.Item.OnePageId` to identify an action even when you rearrange the bar.

## Stack Apply and Cancel vertically

Append this to the same program. The built-in `ApplyCancelGOL` enum puts the glyph on the left. Swap in `ApplyCancelGOR` to move it to the right.

```csharp
var actions = new OPClickableStackImpl();
await actions.Ready;
actions.Orientation = ClickableStackOrientation.Vertical;
actions.Configure<ApplyCancelGOL>();
actions.AutoRowHeight = 0.07;
actions.UpdateViewportHeight(800);
Console.WriteLine($"{actions.RowCount} rows, {actions.StackHeight:0.##} DIPs");
```

That gives you **2 rows, 112 DIPs**. Each row takes 7% of the viewport height, clamped to 48–72 device-independent pixels. A presenter supplies the viewport height in a running UI. Set `AutoRowHeight` to `null` to leave the sizing to the presenter.

## Open a menu from any edge

The same enum approach works for a menu drawer. In a separate `EditorMenu.cs` file, choose the edge where the menu should appear.

```csharp
using IVSoftware.OnePage.Portable.Interface.Views;
using IVSoftware.OnePage.Portable.Interface.Views.Attributes;

[OnePageMenuDrawerEdge(MenuDrawerEdge.Left)]
public enum EditorMenu { Open, SaveAs, Settings }
```

When the user clicks **More**, ask the drawer attached to your page to present that enum.

```csharp
drawer.Present<EditorMenu>();
```

Choose `Left`, `Right`, `Top` or `Bottom` on the declaration. The platform presents the drawer. Your portable click handler receives the selected member, such as `EditorMenu.Settings`.

## Give a gesture surface named zones

Suppose the center opens a card and the corners offer other actions. The portable `OPGestureSurfaceImpl` turns a position into an enum member. Your UI supplies the pointer coordinates and decides how to highlight the result.

Append this to `Program.cs` to try the nine regions.

```csharp
var surface = new OPGestureSurfaceImpl();
await surface.Ready;
surface.Configure(GestureSurfacePreset._3x3);

Console.WriteLine(surface.ZoneAt(0.5, 0.5)); // Center
Console.WriteLine(surface.ZoneAt(0.9, 0.1)); // TopRight
```

Use fractions of the surface width and height, measured from its top left. Each coordinate starts at 0 and stops just short of 1. Outside the surface, `ZoneAt` returns `null`.

| Preset | Layout | How to name your own zones |
| --- | --- | --- |
| `_1x1` | One target (default) | Declare one enum member. |
| `_2x2` | Four quadrants | Assign each `SurfaceQuadrant` once. |
| `_3x3` | Nine regions | Assign each `SurfaceRegion` once. |

To get your own action names back, put this enum in `CardActions.cs`.

```csharp
using IVSoftware.OnePage.Portable.Clickables;

public enum CardActions
{
    [OnePageZone<SurfaceQuadrant>(SurfaceQuadrant.TopLeft)]
    Open,

    [OnePageZone<SurfaceQuadrant>(SurfaceQuadrant.TopRight)]
    Copy,

    [OnePageZone<SurfaceQuadrant>(SurfaceQuadrant.BottomLeft)]
    Move,

    [OnePageZone<SurfaceQuadrant>(SurfaceQuadrant.BottomRight)]
    Archive
}
```

Now change the configuration on the same surface.

```csharp
surface.Configure<CardActions>();
Console.WriteLine(surface.ZoneAt(0.9, 0.1)); // Copy
```

Each attribute places an action. Reordering the declarations or changing their numeric values leaves the positions intact. For a nine-member enum, use the same pattern with `[OnePageZone<SurfaceRegion>(SurfaceRegion.Center)]` and the eight surrounding regions.
