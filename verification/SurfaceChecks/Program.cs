using IVSoftware.OnePage.Portable.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;

var surface = new OPGestureSurfaceImpl();
await surface.Ready;
IOnePageConfigurable config = surface;
int checks = 0, changes = 0;
ConfigurationChangedEventArgs? last = null;
config.ConfigurationChanged += (sender, e) =>
{
    changes++;
    last = (ConfigurationChangedEventArgs)e;
    Check(sender == surface && last.Configuration == surface.ZoneType);
};
void Check(bool ok)
{
    if (!ok) throw new Exception($"Check {checks+1} failed.");
    checks++;
}
Check(surface.Layout == GestureSurfacePreset._1x1);
Check(Equals(surface.ZoneAt(0,0), WholeSurface.All));
Check(Equals(surface.ZoneAt(.999,.999), WholeSurface.All));
config.Configure(GestureSurfacePreset._2x2);
Check(Equals(last?.Preset, GestureSurfacePreset._2x2));
Check(Equals(surface.ZoneAt(0,0), SurfaceQuadrant.TopLeft));
Check(Equals(surface.ZoneAt(.5,0), SurfaceQuadrant.TopRight));
Check(Equals(surface.ZoneAt(0,.5), SurfaceQuadrant.BottomLeft));
Check(Equals(surface.ZoneAt(.5,.5), SurfaceQuadrant.BottomRight));
foreach (var v in new[] { -0.001, 1, double.NaN, double.PositiveInfinity, double.NegativeInfinity })
    Check(surface.ZoneAt(v,0) is null && surface.ZoneAt(0,v) is null);
config.Configure<Actions>();
Check(last?.Preset is null && surface.Layout == GestureSurfacePreset._2x2);
Check(Equals(surface.ZoneAt(.6,.2), Actions.Copy));
Check(Equals(surface.ZoneAt(0,0), Actions.Open));
Check(Equals(surface.ZoneAt(.2,.6), Actions.Save));
Check(Equals(surface.ZoneAt(.9,.9), Actions.Close));
config.Configure(typeof(Actions));
Check(changes == 2);
foreach(var type in new[] { typeof(string), typeof(Alias), typeof(Missing), typeof(Duplicate), typeof(Unknown), typeof(Invalid), typeof(Bits), typeof(GestureSurfacePreset) })
{
    try {config.Configure(type);Check(false);} catch(ArgumentException) {}
    Check(surface.ZoneType == typeof(Actions) && changes == 2);
}
try {config.Configure((GestureSurfacePreset)500);Check(false);} catch(ArgumentException) {}
Check(changes == 2);
config.Configure(GestureSurfacePreset._1x1);
Check(Equals(surface.ZoneAt(.7,.8), WholeSurface.All));
config.Configure(Presets.Actions);
Check(Equals(surface.ZoneAt(.8,.9), Actions.Close) && changes == 4);
config.Configure<Single>();
Check(surface.Layout == GestureSurfacePreset._1x1 && Equals(surface.ZoneAt(.99,.99), Single.Custom));
config.Configure(GestureSurfacePreset._3x3);
Check(surface.Layout == GestureSurfacePreset._3x3 && Equals(last?.Preset, GestureSurfacePreset._3x3));
SurfaceRegion[] regions =
[
    SurfaceRegion.TopLeft, SurfaceRegion.Top, SurfaceRegion.TopRight,
    SurfaceRegion.Left, SurfaceRegion.Center, SurfaceRegion.Right,
    SurfaceRegion.BottomLeft, SurfaceRegion.Bottom, SurfaceRegion.BottomRight
];
for (int i = 0; i < 9; i++)
    Check(Equals(surface.ZoneAt((i % 3 + .5) / 3, (i / 3 + .5) / 3), regions[i]));

double third = 1d / 3;
Check(Equals(surface.ZoneAt(Math.BitDecrement(third), third), SurfaceRegion.Left));
Check(Equals(surface.ZoneAt(third, Math.BitDecrement(third)), SurfaceRegion.Top));
Check(Equals(surface.ZoneAt(third, third), SurfaceRegion.Center));
Check(Equals(surface.ZoneAt(2 * third, Math.BitDecrement(2 * third)), SurfaceRegion.Right));
Check(Equals(surface.ZoneAt(Math.BitDecrement(2 * third), 2 * third), SurfaceRegion.Bottom));
Check(Equals(surface.ZoneAt(2 * third, 2 * third), SurfaceRegion.BottomRight));
Check(Equals(surface.ZoneAt(Math.BitDecrement(1d), Math.BitDecrement(1d)), SurfaceRegion.BottomRight));
Check(surface.ZoneAt(1, 0) is null && surface.ZoneAt(0, 1) is null);
config.Configure<Nine>();
for (int i = 0; i < 9; i++)
    Check(Equals(surface.ZoneAt((i % 3 + .5) / 3, (i / 3 + .5) / 3), (Nine)(99 - i * 7)));
int before = changes;
config.Configure(typeof(Nine));
Check(changes == before);
foreach (var invalid in new[] { typeof(MissingNine), typeof(DuplicateNine), typeof(UnknownNine), typeof(WrongGeometry), typeof(Sixteen) })
{
    try { config.Configure(invalid); Check(false); } catch (ArgumentException) { }
    Check(changes == before && surface.ZoneType == typeof(Nine) && Equals(surface.ZoneAt(.5,.5), Nine.Z4));
}
config.Configure(GestureSurfacePreset._2x2);
Check(Equals(surface.ZoneAt(.5,.5), SurfaceQuadrant.BottomRight));
await ClickableWalkChecks.RunAsync(Check);
await QueuedWalkChecks.RunAsync(Check);
Console.WriteLine($"{checks} checks passed");
enum Actions
{
    [OnePageZone<SurfaceQuadrant>(SurfaceQuadrant.BottomRight)] Close = 1,
    [OnePageZone<SurfaceQuadrant>(SurfaceQuadrant.TopLeft)] Open = 90,
    [OnePageZone<SurfaceQuadrant>(SurfaceQuadrant.BottomLeft)] Save = 4,
    [OnePageZone<SurfaceQuadrant>(SurfaceQuadrant.TopRight)] Copy = 55
}
enum Single { Custom = 42 }
enum Missing { Open, Save, Copy, Close }
enum Duplicate
{
    [OnePageZone<SurfaceQuadrant>(SurfaceQuadrant.TopLeft)] A,
    [OnePageZone<SurfaceQuadrant>(SurfaceQuadrant.TopLeft)] B,
    [OnePageZone<SurfaceQuadrant>(SurfaceQuadrant.BottomLeft)] C,
    [OnePageZone<SurfaceQuadrant>(SurfaceQuadrant.BottomRight)] D
}
enum Unknown
{
    [OnePageZone<SurfaceQuadrant>(SurfaceQuadrant.TopLeft)] A,
    [OnePageZone<SurfaceQuadrant>((SurfaceQuadrant)99)] B,
    [OnePageZone<SurfaceQuadrant>(SurfaceQuadrant.BottomLeft)] C,
    [OnePageZone<SurfaceQuadrant>(SurfaceQuadrant.BottomRight)] D
}
enum Presets { [OnePagePreset<Actions>] Actions }
enum Alias { A, B, C, D = C }
enum Invalid { A, B, C }
[Flags] enum Bits { A = 0x1, B = 0x2, C = 0x4, D = 0x8 }
enum Nine
{
    [OnePageZone<SurfaceRegion>(SurfaceRegion.TopLeft)] Z0 = 99,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.Top)] Z1 = 92,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.TopRight)] Z2 = 85,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.Left)] Z3 = 78,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.Center)] Z4 = 71,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.Right)] Z5 = 64,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.BottomLeft)] Z6 = 57,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.Bottom)] Z7 = 50,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.BottomRight)] Z8 = 43
}
enum MissingNine
{
     Z0 = 99,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.Top)] Z1 = 92,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.TopRight)] Z2 = 85,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.Left)] Z3 = 78,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.Center)] Z4 = 71,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.Right)] Z5 = 64,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.BottomLeft)] Z6 = 57,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.Bottom)] Z7 = 50,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.BottomRight)] Z8 = 43
}
enum DuplicateNine
{
    [OnePageZone<SurfaceRegion>(SurfaceRegion.Center)] Z0 = 99,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.Top)] Z1 = 92,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.TopRight)] Z2 = 85,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.Left)] Z3 = 78,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.Center)] Z4 = 71,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.Right)] Z5 = 64,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.BottomLeft)] Z6 = 57,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.Bottom)] Z7 = 50,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.BottomRight)] Z8 = 43
}
enum UnknownNine
{
    [OnePageZone<SurfaceRegion>((SurfaceRegion)99)] Z0 = 99,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.Top)] Z1 = 92,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.TopRight)] Z2 = 85,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.Left)] Z3 = 78,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.Center)] Z4 = 71,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.Right)] Z5 = 64,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.BottomLeft)] Z6 = 57,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.Bottom)] Z7 = 50,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.BottomRight)] Z8 = 43
}
enum WrongGeometry
{
    [OnePageZone<SurfaceQuadrant>(SurfaceQuadrant.TopLeft)] Z0 = 99,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.Top)] Z1 = 92,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.TopRight)] Z2 = 85,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.Left)] Z3 = 78,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.Center)] Z4 = 71,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.Right)] Z5 = 64,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.BottomLeft)] Z6 = 57,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.Bottom)] Z7 = 50,
    [OnePageZone<SurfaceRegion>(SurfaceRegion.BottomRight)] Z8 = 43
}
enum Sixteen { A, B, C, D, E, F, G, H, I, J, K, L, M, N, O, P }
