> [!WARNING]
> ```text
>             VERSION 1.0.0 — BETA
>        MORE BETA VERSIONS ARE COMING
>
> ALL METHODS AND PROPERTIES IN THIS PACKAGE --
>        EVEN THOSE BASED ON REAL CODE --
>           ARE ENTIRELY FICTIONAL.
>
>    REFERENCES TO PUBLISHED NUGET BUNDLES
>        IN THE REAL IVS ECOSYSTEM ARE
>            IMPERSONATED...POORLY.
>
>       THE FOLLOWING CODEBASE CONTAINS
>  COARSE WORKING ASSUMPTIONS AND DUE TO ITS BETA
>       NATURE IT SHOULD NOT BE ADOPTED
>                  BY ANYONE.
> ```

**On a serious note:** We strive to avoid breaking changes in all but the most dire circumstances. However, we reserve the right to introduce breaking changes in any prerelease prior to the stable release of 1.0.0.

# OnePage Clickables

An `OPButton` is a .NET MAUI `Button` with a `OnePageId`. Give it an enum value like `EditorActions.Edit` and OnePage can identify the action wherever you put the button.

You can implement `IOnePageButton` yourself or start with `OPButton`. It uses this package’s `OPButtonImpl` to handle clicks, presses, long presses and releases in shared .NET code.

## A square Edit button for a horizontal bar

Which **Edit** button would you put on your toolbar?

| Style | Glyph above | Glyph below |
| --- | :---: | :---: |
| Button | ![Edit button with glyph top](./IVSoftware.OnePage.Portable.Clickables/img/edit-button-top.png) | ![Edit button with glyph bottom](./IVSoftware.OnePage.Portable.Clickables/img/edit-button-bottom.png) |
| Link | ![Edit link with glyph top](./IVSoftware.OnePage.Portable.Clickables/img/edit-link-top.png) | ![Edit link with glyph bottom](./IVSoftware.OnePage.Portable.Clickables/img/edit-link-bottom.png) |

Set `WidthTracksHeight` to `true` to keep a button square as its height changes. A horizontal stack does this for you.

The **V** in `OnePageVButtonAppearance` describes the vertical arrangement *inside* the button. Start with `GlyphPlusText`. Add `GlyphOnBottom` to move the pencil below the caption or `Link` to remove the frame. You can combine both flags.

## A wide Apply button for a vertical stack

For a modal choice like **Apply**, you might want the check mark beside the caption.

| Style | Glyph left | Glyph right |
| --- | :---: | :---: |
| Button | ![Apply button with glyph left](./IVSoftware.OnePage.Portable.Clickables/img/apply-button-left.png) | ![Apply button with glyph right](./IVSoftware.OnePage.Portable.Clickables/img/apply-button-right.png) |
| Link | ![Apply link with glyph left](./IVSoftware.OnePage.Portable.Clickables/img/apply-link-left.png) | ![Apply link with glyph right](./IVSoftware.OnePage.Portable.Clickables/img/apply-link-right.png) |

A vertical stack sets `WidthTracksHeight` to `false`, leaving room for a wider button. The **H** in `OnePageHButtonAppearance` describes the horizontal arrangement of the glyph and caption. Combine `GlyphPlusText` with `GlyphOnRight` for the right column or `Link` for the bottom row.

## Combine buttons in a clickable stack

Group **Edit** with **Add**, **Delete** and **More** to make a command bar. An `OPClickableStackImpl` lets you handle all four buttons with one command.

![A horizontal command bar with Add, Edit, Delete and More](./IVSoftware.OnePage.Portable.Clickables/img/editor-stack.png)

Declare one enum member per button. The appearance attribute applies to the whole group, and each member picks its own glyph.

```csharp
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using Icon = IVSoftware.OnePage.Portable.Interface.Mappable.Enums.StdOnePageIcons;

[OnePageVButtonAppearance(OnePageVButtonAppearance.GlyphPlusText |
                          OnePageVButtonAppearance.Link)]
public enum EditorActions
{
    [OnePageGlyph<Icon>(Icon.Add)] Add,
    [OnePageGlyph<Icon>(Icon.Edit)] Edit,
    [OnePageGlyph<Icon>(Icon.Delete)] Delete,
    [OnePageGlyph<Icon>(Icon.EllipsisHorizontal)] More
}
```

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
var edit = bar.Buttons.Single(b => Equals(b.OnePageId, EditorActions.Edit));
edit.PerformClickableEvent(edit, new ClickableEventArgs(edit, ClickableEventType.Clicked));
```

The console prints **Clicked Edit**. The command filters for clicks because it also receives presses, long presses and releases. Use `context.Item.OnePageId` to identify an action even when you rearrange the bar.

Want a long press on **Edit** to do something different? Handle `ClickableEventType.LongPressed` in the same command and set `LongPressDelay` on the button to tune the timing.

A button can also pass input up the OnePage XML model. Each ancestor that implements `IOnePageClickableSink` gets a chance to handle it. Set `Handled` when the action is complete, or leave it clear for the next sink.

### Stack Apply and Cancel vertically

![Apply above Cancel with the check boxes on the left](./IVSoftware.OnePage.Portable.Clickables/img/apply-cancel-stack.png)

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
