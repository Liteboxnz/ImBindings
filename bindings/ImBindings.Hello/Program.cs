using ImBindings;

// Headless frame, same calls a desktop or browser-wasm host would make.
// There is no window: DisplaySize tells Dear ImGui how big the screen is.
var context = ImGui.CreateContext();
try
{
    var io = ImGui.GetIO();
    io.IniFilename = null;
    io.DisplaySize = new Vec2(800, 600);
    io.DeltaTime = 1f / 60f;
    io.BackendFlags |= ImGuiBackendFlags.RendererHasTextures;

    var clicks = 0;
    var value = 0.5f;

    for (var frame = 0; frame < 2; frame++)
    {
        ImGui.SetNextWindowSize(new Vec2(400, 200), ImGuiCond.Always);
        ImGui.NewFrame();
        if (ImGui.Begin("Hello ImGui"u8))
        {
            ImGui.Text("Hello from Dear ImGui!"u8);
            if (ImGui.Button("Click me"u8))
                clicks++;
            ImGui.SameLine();
            ImGui.Text($"Clicked {clicks} times");
            ImGui.SliderFloat("Value"u8, ref value, 0f, 1f);
        }
        ImGui.End();
        ImGui.Render();
    }

    var draw = ImGui.GetDrawData();
    Console.WriteLine(
        $"ImGui {ImGui.GetVersion()} valid={draw.Valid} vtx={draw.TotalVtxCount} idx={draw.TotalIdxCount} lists={draw.CmdListCount}");
    if (!draw.Valid || draw.TotalVtxCount <= 0)
        return 1;
    return 0;
}
finally
{
    ImGui.DestroyContext(context);
}
