using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Events;
using IVSoftware.Portable.Common.Attributes;

namespace IVSoftware.OnePage.Portable.Clickables;

/// <summary>
/// Selects a whole surface, four quadrants or nine equal regions.
/// </summary>
[NotFlags]
public enum GestureSurfacePreset
{
    [OnePagePreset<WholeSurface>]
    _1x1,

    [OnePagePreset<SurfaceQuadrant>]
    _2x2,

    [OnePagePreset<SurfaceRegion>]
    _3x3
}

[NotFlags]
public enum WholeSurface { All }

/// <summary>
/// Assigns an application identity to a named zone independently of its enum value.
/// </summary>
[AttributeUsage(AttributeTargets.Field)]
public sealed class OnePageZoneAttribute<T>(T zone) : OnePageAttribute where T : struct, Enum
{
    public T Zone { get; } = zone;
}

[NotFlags]
public enum SurfaceQuadrant
{
    [OnePageZone<SurfaceQuadrant>(SurfaceQuadrant.TopLeft)]
    TopLeft,

    [OnePageZone<SurfaceQuadrant>(SurfaceQuadrant.TopRight)]
    TopRight,

    [OnePageZone<SurfaceQuadrant>(SurfaceQuadrant.BottomLeft)]
    BottomLeft,

    [OnePageZone<SurfaceQuadrant>(SurfaceQuadrant.BottomRight)]
    BottomRight
}

[NotFlags]
public enum SurfaceRegion
{
    [OnePageZone<SurfaceRegion>(SurfaceRegion.TopLeft)]
    TopLeft,

    [OnePageZone<SurfaceRegion>(SurfaceRegion.Top)]
    Top,

    [OnePageZone<SurfaceRegion>(SurfaceRegion.TopRight)]
    TopRight,

    [OnePageZone<SurfaceRegion>(SurfaceRegion.Left)]
    Left,

    [OnePageZone<SurfaceRegion>(SurfaceRegion.Center)]
    Center,

    [OnePageZone<SurfaceRegion>(SurfaceRegion.Right)]
    Right,

    [OnePageZone<SurfaceRegion>(SurfaceRegion.BottomLeft)]
    BottomLeft,

    [OnePageZone<SurfaceRegion>(SurfaceRegion.Bottom)]
    Bottom,

    [OnePageZone<SurfaceRegion>(SurfaceRegion.BottomRight)]
    BottomRight
}

/// <summary>
/// Maps normalized positions to clickable zone identities independently of platform geometry.
/// </summary>
public interface IOnePageGestureSurface : IOnePageClickable, IOnePageConfigurable
{
    GestureSurfacePreset Layout { get; }
    Type ZoneType { get; }
    Enum? ZoneAt(double x, double y);
}

/// <summary>
/// Owns a bounded zone configuration for one clickable surface.
/// </summary>
/// <remarks>
/// One member covers the surface. Assign each of four members a distinct SurfaceQuadrant
/// or each of nine members a distinct SurfaceRegion.
/// The member values are identities and need not be consecutive.
/// </remarks>
public class OPGestureSurfaceImpl : OPClickableImpl, IOnePageGestureSurface
{
    public OPGestureSurfaceImpl() : this(null) { }

    public OPGestureSurfaceImpl(IOnePagePlatformContext? platformContext) : base(platformContext) { }

    private Enum[] _zones = [WholeSurface.All];

    public GestureSurfacePreset Layout => _zones.Length switch
    {
        1 => GestureSurfacePreset._1x1,
        4 => GestureSurfacePreset._2x2,
        9 => GestureSurfacePreset._3x3,
        _ => throw new InvalidOperationException()
    };

    public Type ZoneType => _zones[0].GetType();

    public event EventHandler ConfigurationChanged = delegate { };

    public void Configure<T>() where T : struct, Enum => Configure(typeof(T));

    public void Configure(Type type)
    {
        if (type is null) throw new ArgumentNullException(nameof(type));
        Apply(type, new ConfigurationChangedEventArgs(type));
    }

    public void Configure(Enum preset)
    {
        if (preset is null) throw new ArgumentNullException(nameof(preset));
        var args = new ConfigurationChangedEventArgs(preset);
        if (args.Configuration is not { } type || type == preset.GetType())
            throw new ArgumentException("Select a preset with a OnePagePreset zone enum.", nameof(preset));
        Apply(type, args);
    }

    private void Apply(Type type, ConfigurationChangedEventArgs args)
    {
        if (!type.IsEnum || type.IsDefined(typeof(FlagsAttribute), false))
            throw new ArgumentException("Zones require a non-flags enum.", nameof(type));
        if (type == ZoneType) return;

        var zones = Enum.GetValues(type).Cast<Enum>().ToArray();
        if (zones.Length is not (1 or 4 or 9) || zones.Distinct().Count() != zones.Length)
            throw new ArgumentException("Declare one, four or nine unique zone identities.", nameof(type));

        zones = zones.Length switch
        {
            4 => Map(zones, SurfaceQuadrant.TopLeft, SurfaceQuadrant.TopRight,
                            SurfaceQuadrant.BottomLeft, SurfaceQuadrant.BottomRight),
            9 => Map(zones, SurfaceRegion.TopLeft, SurfaceRegion.Top, SurfaceRegion.TopRight,
                            SurfaceRegion.Left, SurfaceRegion.Center, SurfaceRegion.Right,
                            SurfaceRegion.BottomLeft, SurfaceRegion.Bottom, SurfaceRegion.BottomRight),
            _ => zones
        };

        var previous = Layout;
        _zones = zones;
        OnPropertyChanged(nameof(ZoneType));
        if (Layout != previous) OnPropertyChanged(nameof(Layout));
        ConfigurationChanged(this, args);
    }

    private static Enum[] Map<T>(Enum[] identities, params T[] positions) where T : struct, Enum
    {
        var result = new Enum[positions.Length];
        foreach (var identity in identities)
        {
            var attribute = identity.GetOnePageAttribute<OnePageZoneAttribute<T>>();
            var index = attribute is null ? -1 : Array.IndexOf(positions, attribute.Zone);
            if (index < 0 || result[index] is not null)
                throw new ArgumentException($"Assign each {typeof(T).Name} exactly once with OnePageZone<{typeof(T).Name}>.");
            result[index] = identity;
        }
        return result;
    }

    /// <summary>
    /// Returns null outside [0, 1). Internal boundaries belong to the right or lower cell.
    /// </summary>
    public Enum? ZoneAt(double x, double y)
    {
        if (!(x >= 0 && x < 1 && y >= 0 && y < 1)) return null;
        if (_zones.Length == 1) return _zones[0];
        int side = _zones.Length == 4 ? 2 : 3;
        int column = (int)(x * side);
        int row = (int)(y * side);
        return _zones[row * side + column];
    }
}
