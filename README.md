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

# IVSoftware.OnePage.Portable.Clickables

Portable clickable gestures and sink routing for OnePage.

Package ID: IVSoftware.OnePage.Portable.Clickables

Version: 1.0.0-beta.0

Owns OPClickableImpl, OPButtonImpl, OPClickableSinkImpl, clickable contracts, input event arguments, and the internal XML sink walker. The shared Mappable contracts and model foundation remain in Portable Mappable.

Targets .NET Standard 2.0 and has no native UI dependency. Sibling projects under OnePage (Prisma) define the source-development arrangement. Local builds do not establish package validation or publication.

`IVSoftware.OnePage.Portable.Clickables.Nemesis.Tests` owns the portable gesture,
sink routing, and platform interop tests moved from Mappable. It references the
Clickables source project and runs through its executable MSTest runner. The
sibling Mappable checkout supplies the existing foundation project reference.
The suite retains sequential execution because modifier requests use shared
framework state.


## Clickable command context

`ClickableCommandContext` carries a descendant clickable event into an application
command without a platform dependency. Its getter-only `Sender` retains the
event sender; `EventArgs` retains the original `ClickableEventArgs` instance.
Commands can inspect the sender's OnePage identity and event type, and mutate
the original arguments' Handled or Result to participate in the ongoing dispatch.

`IOnePageClickableStack.ItemClickedCommand` is a nullable `ICommand`, defaulting
to null. `OPClickableStackImpl` retains it, publishes property changes, and owns
execution. It subscribes once to its own `DescendantClickableEvent` during
construction, creates one context per event, and supplies that same instance to
CanExecute and, when allowed, Execute. Execution works through the portable sink
without a native control or a platform command bridge.

All descendant event types are forwarded; selecting which to handle remains
with the command. Handling the original event short-circuits the sink walk at
that stack. Otherwise, ancestor sinks, including the application's top-level
sink, retain their existing role.

MAUI exposes a bindable wrapper through the existing PCI stream. WinForms and
other portable consumers can assign an existing ICommand implementation through
the interface. No new concrete command implementation or platform dependency is
required; each caller supplies its command.

## Clickable stack row sizing

`IOnePageClickableStack.AutoRowHeight` describes **the height of each row when
visible, regardless of the number of rows**. It is the sole stack-specific height
setting; `ButtonHeight` has been retired.

The nullable value is a viewport fraction: `0.07` requests seven percent of the
owning viewport height, clamped to 48–72 DIPs per complete row including vertical
spacing. Row count affects total stack height without changing the height of an
individual row. Horizontal stacks reserve one row for active buttons; vertical
stacks give each active configuration member its own row in one column.
Changing Orientation updates row count and total height.

`null` disables the override. Computed row and button dimensions are also null
while auto sizing is off or no valid viewport is available, leaving measurement
and sizing to the native presentation's current styles. An empty stack collapses;
Blank reserves a styled row or the computed viewport-sized row. Vertical modal
presets Blank1x, Blank2x and Blank3x reserve one, two and three rows without
creating clickable sources. ApplyCancel redirects to members declaring the existing
Checked and Unchecked glyphs for Apply and Cancel through OnePageGlyph attributes.

This per-row contract has no direct native XAML equivalent. A platform control's
`HeightRequest` describes its entire height. The MAUI adapter exposes the custom
`AutoRowHeight` as a bindable property for XAML consumers.

## Namespace policy

The package and its CLR namespace are plural: `IVSoftware.OnePage.Portable.Clickables`.
Individual types remain singular, such as `OPClickableImpl` and `OPButtonImpl`.
Input event types live in `.Clickables.Events`. The Mappable foundation uses
`IVSoftware.OnePage.Portable.Mappable` and its existing functional subnamespaces.

These source-development namespaces replace the former shared root namespaces.
Consumers must update their imports when adopting this source revision.
The MAUI Clickables peer registers the portable namespaces for the common OnePage
XAML URI; this portable library retains no MAUI dependency.
