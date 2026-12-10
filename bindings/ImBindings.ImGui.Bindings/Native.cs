using System.Runtime.InteropServices;

namespace ImBindings;

/// <summary>
/// Direct calls into <c>imbindings_api.h</c>. Arguments are primitives and pointers only.
/// </summary>
internal static partial class Native
{
    private const string Lib = "imgui";

    [LibraryImport(Lib, EntryPoint = "igCreateContext")]
    internal static partial nint CreateContext(nint sharedFontAtlas);

    [LibraryImport(Lib, EntryPoint = "igDestroyContext")]
    internal static partial void DestroyContext(nint ctx);

    [LibraryImport(Lib, EntryPoint = "igGetCurrentContext")]
    internal static partial nint GetCurrentContext();

    [LibraryImport(Lib, EntryPoint = "igSetCurrentContext")]
    internal static partial void SetCurrentContext(nint ctx);

    [LibraryImport(Lib, EntryPoint = "igGetIO")]
    internal static partial nint GetIO();

    [LibraryImport(Lib, EntryPoint = "igGetVersion")]
    internal static partial nint GetVersion();

    [LibraryImport(Lib, EntryPoint = "igNewFrame")]
    internal static partial void NewFrame();

    [LibraryImport(Lib, EntryPoint = "igEndFrame")]
    internal static partial void EndFrame();

    [LibraryImport(Lib, EntryPoint = "igRender")]
    internal static partial void Render();

    [LibraryImport(Lib, EntryPoint = "igGetDrawData")]
    internal static partial nint GetDrawData();

    [LibraryImport(Lib, EntryPoint = "igIo_SetConfigFlags")]
    internal static partial void IoSetConfigFlags(nint io, int flags);

    [LibraryImport(Lib, EntryPoint = "igIo_GetConfigFlags")]
    internal static partial int IoGetConfigFlags(nint io);

    [LibraryImport(Lib, EntryPoint = "igIo_SetBackendFlags")]
    internal static partial void IoSetBackendFlags(nint io, int flags);

    [LibraryImport(Lib, EntryPoint = "igIo_GetBackendFlags")]
    internal static partial int IoGetBackendFlags(nint io);

    [LibraryImport(Lib, EntryPoint = "igIo_SetDisplaySize")]
    internal static partial void IoSetDisplaySize(nint io, float x, float y);

    [LibraryImport(Lib, EntryPoint = "igIo_GetDisplaySize")]
    internal static partial void IoGetDisplaySize(nint io, out float x, out float y);

    [LibraryImport(Lib, EntryPoint = "igIo_SetDeltaTime")]
    internal static partial void IoSetDeltaTime(nint io, float deltaTime);

    [LibraryImport(Lib, EntryPoint = "igIo_GetDeltaTime")]
    internal static partial float IoGetDeltaTime(nint io);

    [LibraryImport(Lib, EntryPoint = "igIo_SetIniFilename")]
    internal static partial void IoSetIniFilename(nint io, nint filename);

    [LibraryImport(Lib, EntryPoint = "igIo_GetIniFilename")]
    internal static partial nint IoGetIniFilename(nint io);

    [LibraryImport(Lib, EntryPoint = "igIo_GetMousePos")]
    internal static partial void IoGetMousePos(nint io, out float x, out float y);

    [LibraryImport(Lib, EntryPoint = "igIo_GetWantCaptureMouse")]
    internal static partial byte IoGetWantCaptureMouse(nint io);

    [LibraryImport(Lib, EntryPoint = "igIo_GetWantCaptureKeyboard")]
    internal static partial byte IoGetWantCaptureKeyboard(nint io);

    [LibraryImport(Lib, EntryPoint = "igIo_AddMousePosEvent")]
    internal static partial void IoAddMousePosEvent(nint io, float x, float y);

    [LibraryImport(Lib, EntryPoint = "igIo_AddMouseButtonEvent")]
    internal static partial void IoAddMouseButtonEvent(nint io, int button, int down);

    [LibraryImport(Lib, EntryPoint = "igIo_AddMouseWheelEvent")]
    internal static partial void IoAddMouseWheelEvent(nint io, float wheelX, float wheelY);

    [LibraryImport(Lib, EntryPoint = "igIo_AddKeyEvent")]
    internal static partial void IoAddKeyEvent(nint io, int key, int down);

    [LibraryImport(Lib, EntryPoint = "igIo_AddInputCharacter")]
    internal static partial void IoAddInputCharacter(nint io, uint c);

    [LibraryImport(Lib, EntryPoint = "igSetNextWindowSize")]
    internal static partial void SetNextWindowSize(float width, float height, int cond);

    [LibraryImport(Lib, EntryPoint = "igBegin")]
    internal static partial byte Begin(nint name, nint pOpen, int flags);

    [LibraryImport(Lib, EntryPoint = "igEnd")]
    internal static partial void End();

    [LibraryImport(Lib, EntryPoint = "igTextUnformatted")]
    internal static partial void TextUnformatted(nint text, nint textEnd);

    [LibraryImport(Lib, EntryPoint = "igButton")]
    internal static partial byte Button(nint label, float width, float height);

    [LibraryImport(Lib, EntryPoint = "igSameLine")]
    internal static partial void SameLine(float offsetFromStartX, float spacing);

    [LibraryImport(Lib, EntryPoint = "igSliderFloat")]
    internal static partial byte SliderFloat(nint label, ref float value, float valueMin, float valueMax);

    [LibraryImport(Lib, EntryPoint = "igDrawData_GetValid")]
    internal static partial byte DrawDataGetValid(nint drawData);

    [LibraryImport(Lib, EntryPoint = "igDrawData_GetTotalVtxCount")]
    internal static partial int DrawDataGetTotalVtxCount(nint drawData);

    [LibraryImport(Lib, EntryPoint = "igDrawData_GetTotalIdxCount")]
    internal static partial int DrawDataGetTotalIdxCount(nint drawData);

    [LibraryImport(Lib, EntryPoint = "igDrawData_GetCmdListCount")]
    internal static partial int DrawDataGetCmdListCount(nint drawData);

    [LibraryImport(Lib, EntryPoint = "igDrawData_GetDisplaySize")]
    internal static partial void DrawDataGetDisplaySize(nint drawData, out float x, out float y);
}
