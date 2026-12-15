using IVSoftware.OnePage.Portable.Interface.Mappable;
using System.IO;
using System.Linq;

namespace IVSoftware.OnePage.Portable.Clickables
{
    public partial class OPClickableStackImpl
    {
        private void TraceZeroButtons(string stage, OPButtonImpl? button)
        {
            IOnePageMappable owner = button is null ? this : button;
            var attrs = string.Join(", ", owner.XOP.Attributes().Select(a =>
                a.Name + ":" + a.GetType().Name));
            var text = $"{stage}; Authority={PCIAuthorities[nameof(Configure)].Authority}; Buttons={Buttons.Count}; Children={XOP.Elements().Count()}; Parent={owner.XOP.Parent?.Name}; Attrs={attrs}\n{owner.XOP}\n";
            File.AppendAllText(@"C:\Users\tgreg\.codex\visualizations\2026\12\15\01a279b5-2267-79a1-b6af-65b08793532e\zero-buttons-stages.txt", text);
        }
    }
}