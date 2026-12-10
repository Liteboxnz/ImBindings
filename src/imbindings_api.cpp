#include "imbindings_api.h"

#include "imgui.h"

namespace
{

ImGuiIO* io_of(void* io)
{
    return static_cast<ImGuiIO*>(io);
}

ImDrawData* draw_data_of(void* draw_data)
{
    return static_cast<ImDrawData*>(draw_data);
}

} // namespace

void* igCreateContext(void* shared_font_atlas)
{
    return ImGui::CreateContext(static_cast<ImFontAtlas*>(shared_font_atlas));
}

void igDestroyContext(void* ctx)
{
    ImGui::DestroyContext(static_cast<ImGuiContext*>(ctx));
}

void* igGetCurrentContext(void)
{
    return ImGui::GetCurrentContext();
}

void igSetCurrentContext(void* ctx)
{
    ImGui::SetCurrentContext(static_cast<ImGuiContext*>(ctx));
}

void* igGetIO(void)
{
    return &ImGui::GetIO();
}

const char* igGetVersion(void)
{
    return ImGui::GetVersion();
}

void igNewFrame(void)
{
    ImGui::NewFrame();
}

void igEndFrame(void)
{
    ImGui::EndFrame();
}

void igRender(void)
{
    ImGui::Render();
}

void* igGetDrawData(void)
{
    return ImGui::GetDrawData();
}

void igIo_SetConfigFlags(void* io, int flags)
{
    io_of(io)->ConfigFlags = flags;
}

int igIo_GetConfigFlags(void* io)
{
    return io_of(io)->ConfigFlags;
}

void igIo_SetBackendFlags(void* io, int flags)
{
    io_of(io)->BackendFlags = flags;
}

int igIo_GetBackendFlags(void* io)
{
    return io_of(io)->BackendFlags;
}

void igIo_SetDisplaySize(void* io, float x, float y)
{
    io_of(io)->DisplaySize = ImVec2(x, y);
}

void igIo_GetDisplaySize(void* io, float* x, float* y)
{
    const ImVec2 size = io_of(io)->DisplaySize;
    if (x)
        *x = size.x;
    if (y)
        *y = size.y;
}

void igIo_SetDeltaTime(void* io, float delta_time)
{
    io_of(io)->DeltaTime = delta_time;
}

float igIo_GetDeltaTime(void* io)
{
    return io_of(io)->DeltaTime;
}

void igIo_SetIniFilename(void* io, const char* filename)
{
    // Dear ImGui stores this pointer. The caller keeps the bytes alive.
    io_of(io)->IniFilename = filename;
}

const char* igIo_GetIniFilename(void* io)
{
    return io_of(io)->IniFilename;
}

void igIo_GetMousePos(void* io, float* x, float* y)
{
    const ImVec2 pos = io_of(io)->MousePos;
    if (x)
        *x = pos.x;
    if (y)
        *y = pos.y;
}

uint8_t igIo_GetWantCaptureMouse(void* io)
{
    return io_of(io)->WantCaptureMouse ? 1 : 0;
}

uint8_t igIo_GetWantCaptureKeyboard(void* io)
{
    return io_of(io)->WantCaptureKeyboard ? 1 : 0;
}

void igIo_AddMousePosEvent(void* io, float x, float y)
{
    io_of(io)->AddMousePosEvent(x, y);
}

void igIo_AddMouseButtonEvent(void* io, int button, int down)
{
    io_of(io)->AddMouseButtonEvent(button, down != 0);
}

void igIo_AddMouseWheelEvent(void* io, float wheel_x, float wheel_y)
{
    io_of(io)->AddMouseWheelEvent(wheel_x, wheel_y);
}

void igIo_AddKeyEvent(void* io, int key, int down)
{
    io_of(io)->AddKeyEvent(static_cast<ImGuiKey>(key), down != 0);
}

void igIo_AddInputCharacter(void* io, unsigned int c)
{
    io_of(io)->AddInputCharacter(c);
}

void igSetNextWindowSize(float width, float height, int cond)
{
    ImGui::SetNextWindowSize(ImVec2(width, height), cond);
}

uint8_t igBegin(const char* name, uint8_t* p_open, int flags)
{
    bool open = false;
    bool* open_ptr = nullptr;
    if (p_open)
    {
        open = *p_open != 0;
        open_ptr = &open;
    }
    const bool visible = ImGui::Begin(name, open_ptr, flags);
    if (p_open)
        *p_open = open ? 1 : 0;
    return visible ? 1 : 0;
}

void igEnd(void)
{
    ImGui::End();
}

void igTextUnformatted(const char* text, const char* text_end)
{
    ImGui::TextUnformatted(text, text_end);
}

uint8_t igButton(const char* label, float width, float height)
{
    return ImGui::Button(label, ImVec2(width, height)) ? 1 : 0;
}

void igSameLine(float offset_from_start_x, float spacing)
{
    ImGui::SameLine(offset_from_start_x, spacing);
}

uint8_t igSliderFloat(const char* label, float* value, float value_min, float value_max)
{
    return ImGui::SliderFloat(label, value, value_min, value_max) ? 1 : 0;
}

uint8_t igDrawData_GetValid(void* draw_data)
{
    const ImDrawData* data = draw_data_of(draw_data);
    return data && data->Valid ? 1 : 0;
}

int igDrawData_GetTotalVtxCount(void* draw_data)
{
    const ImDrawData* data = draw_data_of(draw_data);
    return data ? data->TotalVtxCount : 0;
}

int igDrawData_GetTotalIdxCount(void* draw_data)
{
    const ImDrawData* data = draw_data_of(draw_data);
    return data ? data->TotalIdxCount : 0;
}

int igDrawData_GetCmdListCount(void* draw_data)
{
    const ImDrawData* data = draw_data_of(draw_data);
    return data ? data->CmdLists.Size : 0;
}

void igDrawData_GetDisplaySize(void* draw_data, float* x, float* y)
{
    const ImDrawData* data = draw_data_of(draw_data);
    const ImVec2 size = data ? data->DisplaySize : ImVec2(0.0f, 0.0f);
    if (x)
        *x = size.x;
    if (y)
        *y = size.y;
}
