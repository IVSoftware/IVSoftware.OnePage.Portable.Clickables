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
        [Indexer]
        public Type? this[MenuDrawerEdge key]
        {
            get =>
                XOP
                .Elements()
                .FirstOrDefault(_ => Equals(_.ToOPID(), key))
                ?.To<Type>();

            private set
            {
                var oldValue = this[key];
                if (!Equals(value, oldValue))
                {
                    XElement? xop =
                        FindBranch(key);
                    if (value is null)
                    {
                        // ^ Null guard
                        // Do not combine these clauses.
                        if (xop is null)
                        {   /* G T K */
                            // N O O P
                        }
                        else
                        {
                            foreach (var item in xop.Elements().ToArray())
                            {
                                foreach (var xba in item.Attributes().OfType<XBoundAttribute>())
                                {
                                    xba.Tag = null!;
                                }
                            }
                            xop.Remove();
                        }
                    }
                    else
                    {
                        if(xop is null)
                        {
                            xop = 
                                new XElement(nameof(StdOnePageXElementName.config))
                                .WithBoundOPID(key)
                                .WithBoundAttributeValue(
                                    value, 
                                    StdOnePageXAttributeName.type,
                                    $"[{value.Name}]")
                                .WithAddLast(XOP);
                        }
                        else
                        {
                            xop.Elements().Remove();
                            xop.Attribute("preset")?.Remove();
                            xop
                                .Attribute(nameof(StdOnePageXAttributeName.type))
                                ?.Remove();
                            xop.SetBoundAttributeValue(
                                value,
                                    StdOnePageXAttributeName.type,
                                    $"[{value.Name}]");
                        }
                        localOnConfigurationAdded();

                        #region L o c a l F x
                        void localOnConfigurationAdded()
                        {
                            // Build each button on the actual menuitem node used by ancestor routing.
                            foreach (var item in Enum.GetValues(value).Cast<Enum>().Distinct()
                                .Where(member => member.GetType().GetField(member.ToString())
                                    ?.IsDefined(typeof(OnePageIgnoreAttribute), false) != true))
                            {
                                var opButton =
                                    new OPButtonImpl()
                                    {
                                        OnePageId = item,
                                        WidthTracksHeight = false,
                                    };
                                opButton.XOP.Name = nameof(StdOnePageXElementName.menuitem);
                                opButton.ReverseLookupXBA()?.Value = $"[{item.ToText()}]";
                                opButton.PXOP = xop;
                            }
                        }
                        #endregion L o c a l F x
                    }
                }
            }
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
