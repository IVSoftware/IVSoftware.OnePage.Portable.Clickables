namespace IVSoftware.OnePage.Portable;

/// <summary>
/// Routes clickable input to model sinks after local dispatch.
/// </summary>
public class OPClickableSourceImpl : OPClickableImpl, IOnePageClickableSource
{
    public OPClickableSourceImpl() { }

    public OPClickableSourceImpl(IOnePagePlatformContext platformContext) : base(platformContext) { }
}
