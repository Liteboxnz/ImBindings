namespace ImBindings;

/// <summary>
/// View of the current context's <c>ImGuiIO</c>. Fields are read and written by the C API,
/// so desktop and browser-wasm share this type even though the native struct layout does not.
/// </summary>
public readonly struct ImGuiIO
{
    private readonly nint _handle;

    internal ImGuiIO(nint handle) => _handle = handle;

    public bool IsNull => _handle == 0;

    public ImGuiConfigFlags ConfigFlags
    {
        get => (ImGuiConfigFlags)Native.IoGetConfigFlags(_handle);
        set => Native.IoSetConfigFlags(_handle, (int)value);
    }

    public ImGuiBackendFlags BackendFlags
    {
        get => (ImGuiBackendFlags)Native.IoGetBackendFlags(_handle);
        set => Native.IoSetBackendFlags(_handle, (int)value);
    }

    public Vec2 DisplaySize
    {
        get
        {
            Native.IoGetDisplaySize(_handle, out var x, out var y);
            return new Vec2(x, y);
        }
        set => Native.IoSetDisplaySize(_handle, value.X, value.Y);
    }

    public float DeltaTime
    {
        get => Native.IoGetDeltaTime(_handle);
        set => Native.IoSetDeltaTime(_handle, value);
    }

    public Vec2 MousePos
    {
        get
        {
            Native.IoGetMousePos(_handle, out var x, out var y);
            return new Vec2(x, y);
        }
    }

    public bool WantCaptureMouse => Native.IoGetWantCaptureMouse(_handle) != 0;

    public bool WantCaptureKeyboard => Native.IoGetWantCaptureKeyboard(_handle) != 0;

    /// <summary>
    /// Assign null to disable the ini file. Dear ImGui stores the pointer, so a managed
    /// string cannot be assigned here. Use <see cref="SetIniFilename"/> for bytes that
    /// outlive the context.
    /// </summary>
    public string? IniFilename
    {
        get
        {
            var pointer = Native.IoGetIniFilename(_handle);
            return pointer == 0 ? null : ImGui.FromUtf8(pointer);
        }
        set
        {
            if (value is not null)
                throw new ArgumentException("Assign null to disable the ini file, or call SetIniFilename with a stable UTF-8 pointer.", nameof(value));
            Native.IoSetIniFilename(_handle, 0);
        }
    }

    public unsafe void SetIniFilename(byte* filename) => Native.IoSetIniFilename(_handle, (nint)filename);

    public void AddMousePosEvent(float x, float y) => Native.IoAddMousePosEvent(_handle, x, y);

    public void AddMouseButtonEvent(int button, bool down) => Native.IoAddMouseButtonEvent(_handle, button, down ? 1 : 0);

    public void AddMouseWheelEvent(float wheelX, float wheelY) => Native.IoAddMouseWheelEvent(_handle, wheelX, wheelY);

    public void AddKeyEvent(int key, bool down) => Native.IoAddKeyEvent(_handle, key, down ? 1 : 0);

    public void AddInputCharacter(uint c) => Native.IoAddInputCharacter(_handle, c);
}
