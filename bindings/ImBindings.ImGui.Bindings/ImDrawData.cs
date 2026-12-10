namespace ImBindings;

/// <summary>
/// Snapshot handles for <c>ImDrawData</c>. Counts and sizes come back as plain ints and floats.
/// </summary>
public readonly struct ImDrawData
{
    private readonly nint _handle;

    internal ImDrawData(nint handle) => _handle = handle;

    public bool IsNull => _handle == 0;

    public bool Valid => Native.DrawDataGetValid(_handle) != 0;

    public int TotalVtxCount => Native.DrawDataGetTotalVtxCount(_handle);

    public int TotalIdxCount => Native.DrawDataGetTotalIdxCount(_handle);

    public int CmdListCount => Native.DrawDataGetCmdListCount(_handle);

    public Vec2 DisplaySize
    {
        get
        {
            Native.DrawDataGetDisplaySize(_handle, out var x, out var y);
            return new Vec2(x, y);
        }
    }
}
