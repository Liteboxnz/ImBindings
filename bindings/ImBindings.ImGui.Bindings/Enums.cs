namespace ImBindings;

[Flags]
public enum ImGuiConfigFlags
{
    None = 0,
    NavEnableKeyboard = 1 << 0,
    NavEnableGamepad = 1 << 1,
    NoMouse = 1 << 4,
    NoMouseCursorChange = 1 << 5,
    NoKeyboard = 1 << 6,
    DockingEnable = 1 << 7,
    ViewportsEnable = 1 << 10,
}

[Flags]
public enum ImGuiBackendFlags
{
    None = 0,
    HasGamepad = 1 << 0,
    HasMouseCursors = 1 << 1,
    HasSetMousePos = 1 << 2,
    RendererHasVtxOffset = 1 << 3,
    RendererHasTextures = 1 << 4,
    RendererHasViewports = 1 << 10,
    PlatformHasViewports = 1 << 11,
}

[Flags]
public enum ImGuiWindowFlags
{
    None = 0,
    NoTitleBar = 1 << 0,
    NoResize = 1 << 1,
    NoMove = 1 << 2,
    NoScrollbar = 1 << 3,
    NoScrollWithMouse = 1 << 4,
    NoCollapse = 1 << 5,
    AlwaysAutoResize = 1 << 6,
    NoBackground = 1 << 7,
    NoSavedSettings = 1 << 8,
    NoMouseInputs = 1 << 9,
}

/// <summary>
/// Passed whole to <c>SetNextWindowSize</c>. Dear ImGui does not treat this as a bitfield.
/// </summary>
public enum ImGuiCond
{
    None = 0,
    Always = 1 << 0,
    Once = 1 << 1,
    FirstUseEver = 1 << 2,
    Appearing = 1 << 3,
}
