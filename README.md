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


## Namespace policy

The package and its CLR namespace are plural: `IVSoftware.OnePage.Portable.Clickables`.
Individual types remain singular, such as `OPClickableImpl` and `OPButtonImpl`.
Input event types live in `.Clickables.Events`. The Mappable foundation uses
`IVSoftware.OnePage.Portable.Mappable` and its existing functional subnamespaces.

These source-development namespaces replace the former shared root namespaces.
Consumers must update their imports when adopting this source revision.
The MAUI Clickables peer registers the portable namespaces for the common OnePage
XAML URI; this portable library retains no MAUI dependency.
