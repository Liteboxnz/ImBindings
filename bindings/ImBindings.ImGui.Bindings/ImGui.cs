using System.Text;

namespace ImBindings;

/// <summary>
/// Dear ImGui entry points. Labels are UTF-8. A <c>u8</c> literal is accepted and terminated here.
/// </summary>
public static class ImGui
{
    public static nint CreateContext(nint sharedFontAtlas = 0) => Native.CreateContext(sharedFontAtlas);

    public static void DestroyContext(nint context = 0) => Native.DestroyContext(context);

    public static nint GetCurrentContext() => Native.GetCurrentContext();

    public static void SetCurrentContext(nint context) => Native.SetCurrentContext(context);

    public static ImGuiIO GetIO() => new(Native.GetIO());

    public static string GetVersion()
    {
        var pointer = Native.GetVersion();
        return pointer == 0 ? string.Empty : FromUtf8(pointer);
    }

    public static void NewFrame() => Native.NewFrame();

    public static void EndFrame() => Native.EndFrame();

    public static void Render() => Native.Render();

    public static ImDrawData GetDrawData() => new(Native.GetDrawData());

    public static void SetNextWindowSize(Vec2 size, ImGuiCond cond = ImGuiCond.None) =>
        Native.SetNextWindowSize(size.X, size.Y, (int)cond);

    public static unsafe bool Begin(ReadOnlySpan<byte> name, ImGuiWindowFlags flags = ImGuiWindowFlags.None)
    {
        var buffer = stackalloc byte[name.Length + 1];
        Utf8.Terminate(name, new Span<byte>(buffer, name.Length + 1));
        return Native.Begin((nint)buffer, 0, (int)flags) != 0;
    }

    public static unsafe bool Begin(ReadOnlySpan<byte> name, ref bool open, ImGuiWindowFlags flags = ImGuiWindowFlags.None)
    {
        var buffer = stackalloc byte[name.Length + 1];
        Utf8.Terminate(name, new Span<byte>(buffer, name.Length + 1));
        byte openByte = open ? (byte)1 : (byte)0;
        var visible = Native.Begin((nint)buffer, (nint)(&openByte), (int)flags) != 0;
        open = openByte != 0;
        return visible;
    }

    public static void End() => Native.End();

    public static void Text(ReadOnlySpan<byte> text) => TextUnformatted(text);

    public static void Text(string text)
    {
        var bytes = Encoding.UTF8.GetBytes(text);
        Text(bytes);
    }

    public static unsafe void TextUnformatted(ReadOnlySpan<byte> text)
    {
        var buffer = stackalloc byte[text.Length + 1];
        Utf8.Terminate(text, new Span<byte>(buffer, text.Length + 1));
        Native.TextUnformatted((nint)buffer, 0);
    }

    public static unsafe bool Button(ReadOnlySpan<byte> label, Vec2 size = default)
    {
        var buffer = stackalloc byte[label.Length + 1];
        Utf8.Terminate(label, new Span<byte>(buffer, label.Length + 1));
        return Native.Button((nint)buffer, size.X, size.Y) != 0;
    }

    public static void SameLine(float offsetFromStartX = 0f, float spacing = -1f) =>
        Native.SameLine(offsetFromStartX, spacing);

    public static unsafe bool SliderFloat(ReadOnlySpan<byte> label, ref float value, float min, float max)
    {
        var buffer = stackalloc byte[label.Length + 1];
        Utf8.Terminate(label, new Span<byte>(buffer, label.Length + 1));
        return Native.SliderFloat((nint)buffer, ref value, min, max) != 0;
    }

    internal static unsafe string FromUtf8(nint pointer)
    {
        var start = (byte*)pointer;
        var length = 0;
        while (start[length] != 0)
            length++;
        return Encoding.UTF8.GetString(start, length);
    }
}
