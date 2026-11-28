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

Owns OnePageClickableImpl, OnePageClickableSinkImpl, and the internal XML sink walker, extracted from Mappable without changing their namespaces or behavior. Shared interfaces, input event arguments, and modifier declarations remain in Mappable.

Targets .NET Standard 2.0 and has no native UI dependency. Sibling projects under OnePage (Prisma) define the source-development arrangement. Local builds do not establish package validation or publication.

`IVSoftware.OnePage.Portable.Clickables.Nemesis.Tests` owns the portable gesture,
sink routing, and platform interop tests moved from Mappable. It references the
Clickables source project and runs through its executable MSTest runner. The
sibling Mappable checkout supplies the existing foundation project reference.
The suite retains sequential execution because modifier requests use shared
framework state.
