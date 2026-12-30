using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Views;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.Portable.Common.Attributes;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System.Collections;
using System.Xml.Linq;
using StdOnePageXAttributeName = IVSoftware.OnePage.Portable.Interface.Mappable.Enums.StdOnePageXAttributeName;
using StdOnePageXElementName = IVSoftware.OnePage.Portable.Interface.Mappable.Enums.StdOnePageXElementName;

namespace IVSoftware.OnePage.Portable.Clickables
{
    public partial class OPMenuDrawerImpl
        : IReadOnlyDictionary<MenuDrawerEdge, Type?>
    {
        private sealed class MenuItems(IOnePageDualKeyLookup lookup, IReadOnlyList<OPButtonImpl> buttons)
        {
            public IOnePageDualKeyLookup Lookup { get; } = lookup;
            public IReadOnlyList<OPButtonImpl> Buttons { get; } = buttons;
        }

        [Indexer]
        public Type? this[MenuDrawerEdge key] => FindBranch(key)?.To<Type>();

        [OnePageSkill("Drawer membership and canonical XOPs",
            "A branch retains its button list and lookup scope. For an indexed OPID the drawer button participates laterally on the destination XOP.",
            "Reuse the existing button in this tab or assign the OPID to a new one. Preserve the destination's name and parent regardless of construction order.",
            "Let clicks ascend the canonical ancestry once. Keep TryVisit as a reentry guard. Reusable identities opt out of indexing with [DualKeyLookupIgnore].")]
        private XElement ConfigureBranch(MenuDrawerEdge edge, Type type, out bool changed)
        {
            var branch = FindBranch(edge);
            var tabs = Framework.Tabs;
            var lookup = tabs.DKL[tabs.ActiveTab];
            changed = branch?.To<Type>() != type || !ReferenceEquals(branch?.Annotation<MenuItems>()?.Lookup, lookup);
            if (!changed) return branch!;

            var indexed = !type.IsDefined(typeof(DualKeyLookupIgnoreAttribute), false);
            var buttons = Enum.GetValues(type).Cast<Enum>().Distinct()
                .Where(item => type.GetField(item.ToString())
                    ?.IsDefined(typeof(OnePageIgnoreAttribute), false) != true)
                .Select(localResolveButton)
                .ToList().AsReadOnly();

            if (branch is null)
                branch = new XElement(nameof(StdOnePageXElementName.config)).WithBoundOPID(edge);
            else
            {
                branch.Attribute("preset")?.Remove();
                branch.Attribute(nameof(StdOnePageXAttributeName.type))?.Remove();
                branch.RemoveAnnotations<MenuItems>();
            }
            branch.AddAnnotation(new MenuItems(lookup, buttons));
            branch.SetBoundAttributeValue(type, StdOnePageXAttributeName.type, $"[{type.Name}]");
            if (branch.Parent is null) XOP.Add(branch);
            return branch;

            #region L o c a l F x
            OPButtonImpl localResolveButton(Enum item)
            {
                if (indexed && lookup.TryGetValue(item, out var node) &&
                    node.To<IOnePageButton>()?.PortableContext is OPButtonImpl retained)
                    return retained;

                return new OPButtonImpl { OnePageId = item, WidthTracksHeight = false };
            }
            #endregion L o c a l F x
        }

        public IEnumerable<MenuDrawerEdge> Keys =>
            Enum.GetValues(typeof(MenuDrawerEdge))
            .OfType<MenuDrawerEdge>();

        public IEnumerable<Type?> Values =>
            Keys
            .Select(_ => this[_]);

        public int Count => Enum.GetValues(typeof(MenuDrawerEdge)).Length;

        public bool ContainsKey(MenuDrawerEdge key) => true;

        public IEnumerator<KeyValuePair<MenuDrawerEdge, Type?>> GetEnumerator()
        {
            foreach (var key in Keys)
            {
                yield return new KeyValuePair<MenuDrawerEdge, Type?>(key, this[key]);
            }
        }

        public bool TryGetValue(MenuDrawerEdge key, out Type? value)
            => (value = this[key]) is not null;

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public event EventHandler? ConfigurationChanged;
    }
}
