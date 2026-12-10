//-----------------------------------------------------------------------------
// C ABI in front of Dear ImGui.
//
// ImGuiIO and ImDrawData contain pointers, so their field offsets differ
// between 64-bit desktop and wasm32. C# must not mirror those structs.
// These functions take and return only pointers, ints, floats, and bytes,
// which have one calling convention on every RID we ship.
//
// Aggregates such as ImVec2 are passed as separate floats. Returning them
// by value is a different ABI on MSVC and on the SysV/wasm compilers.
//-----------------------------------------------------------------------------

#pragma once

#include <stdint.h>

#ifdef __cplusplus
extern "C" {
#endif

void* igCreateContext(void* shared_font_atlas);
void igDestroyContext(void* ctx);
void* igGetCurrentContext(void);
void igSetCurrentContext(void* ctx);

void* igGetIO(void);
const char* igGetVersion(void);

void igNewFrame(void);
void igEndFrame(void);
void igRender(void);
void* igGetDrawData(void);

void igIo_SetConfigFlags(void* io, int flags);
int igIo_GetConfigFlags(void* io);
void igIo_SetBackendFlags(void* io, int flags);
int igIo_GetBackendFlags(void* io);
void igIo_SetDisplaySize(void* io, float x, float y);
void igIo_GetDisplaySize(void* io, float* x, float* y);
void igIo_SetDeltaTime(void* io, float delta_time);
float igIo_GetDeltaTime(void* io);
void igIo_SetIniFilename(void* io, const char* filename);
const char* igIo_GetIniFilename(void* io);
void igIo_GetMousePos(void* io, float* x, float* y);
uint8_t igIo_GetWantCaptureMouse(void* io);
uint8_t igIo_GetWantCaptureKeyboard(void* io);
void igIo_AddMousePosEvent(void* io, float x, float y);
void igIo_AddMouseButtonEvent(void* io, int button, int down);
void igIo_AddMouseWheelEvent(void* io, float wheel_x, float wheel_y);
void igIo_AddKeyEvent(void* io, int key, int down);
void igIo_AddInputCharacter(void* io, unsigned int c);

void igSetNextWindowSize(float width, float height, int cond);
uint8_t igBegin(const char* name, uint8_t* p_open, int flags);
void igEnd(void);
void igTextUnformatted(const char* text, const char* text_end);
uint8_t igButton(const char* label, float width, float height);
void igSameLine(float offset_from_start_x, float spacing);
uint8_t igSliderFloat(const char* label, float* value, float value_min, float value_max);

uint8_t igDrawData_GetValid(void* draw_data);
int igDrawData_GetTotalVtxCount(void* draw_data);
int igDrawData_GetTotalIdxCount(void* draw_data);
int igDrawData_GetCmdListCount(void* draw_data);
void igDrawData_GetDisplaySize(void* draw_data, float* x, float* y);

#ifdef __cplusplus
}
#endif
