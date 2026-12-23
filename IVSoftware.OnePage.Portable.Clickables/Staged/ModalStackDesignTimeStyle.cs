#if DEBUG || USE_STAGED
// Retire when Portable.Interface beta.10 supplies these declarations.
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes.Staged;
using IVSoftware.OnePage.Portable.Interface.Mappable.Enums;
using IVSoftware.Portable.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Interface.Clickables.Staged
{
    public enum ModalStackDesignTimeStyle
    {
        [OnePagePreset<Empty>()]
        Hidden,

        [OnePagePreset<Blank1x>()]
        Blank1x,

        [OnePagePreset<Blank2x>()]
        Blank2x,

        [OnePagePreset<Blank3x>()]
        Blank3x,

        [OnePagePreset<ApplyCancel>()]
        ApplyCancel,

        [OnePagePreset<ApplyCancelLink>()]
        ApplyCancelLink,

        [OnePagePreset<ApplyCancelGOL>()]
        ApplyCancelGOL,

        [OnePagePreset<ApplyCancelGOR>()]
        ApplyCancelGOR,

        [OnePagePreset<ApplyCancelLinkGOL>()]
        ApplyCancelLinkGOL,

        [OnePagePreset<ApplyCancelLinkGOR>()]
        ApplyCancelLinkGOR,
    }

    [DualKeyLookupIgnore]
    [OnePageHButtonAppearance(OnePageHButtonAppearance.GlyphPlusText)]
    public enum ApplyCancelGOL
    {
        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Checked)]
        Apply,

        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Unchecked)]
        Cancel,
    }

    [DualKeyLookupIgnore]
    [OnePageHButtonAppearance(
        OnePageHButtonAppearance.GlyphPlusText |
        OnePageHButtonAppearance.GlyphOnRight)]
    public enum ApplyCancelGOR
    {
        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Checked)]
        Apply,

        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Unchecked)]
        Cancel,
    }

    [DualKeyLookupIgnore]
    [OnePageHButtonAppearance(
        OnePageHButtonAppearance.Link |
        OnePageHButtonAppearance.GlyphPlusText)]
    public enum ApplyCancelLinkGOL
    {
        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Checked)]
        Apply,

        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Unchecked)]
        Cancel,
    }

    [DualKeyLookupIgnore]
    [OnePageHButtonAppearance(
        OnePageHButtonAppearance.Link |
        OnePageHButtonAppearance.GlyphPlusText |
        OnePageHButtonAppearance.GlyphOnRight)]
    public enum ApplyCancelLinkGOR
    {
        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Checked)]
        Apply,

        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Unchecked)]
        Cancel,
    }
}
#endif
