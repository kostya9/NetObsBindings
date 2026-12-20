namespace ObsInterop;

public unsafe partial struct gs_image_file_ex
{
    [NativeTypeName("gs_texture_t *")]
    public gs_texture* texture;

    [NativeTypeName("enum gs_color_format")]
    public gs_color_format format;

    [NativeTypeName("uint32_t")]
    public uint cx;

    [NativeTypeName("uint32_t")]
    public uint cy;

    [NativeTypeName("bool")]
    public byte is_animated_gif;

    [NativeTypeName("bool")]
    public byte frame_updated;

    [NativeTypeName("bool")]
    public byte loaded;

    [NativeTypeName("struct gs_image_file_internal *")]
    public gs_image_file_internal* @internal;

    [NativeTypeName("uint64_t")]
    public ulong cur_time;

    public int cur_frame;

    public int cur_loop;

    [NativeTypeName("uint8_t *")]
    public byte* texture_data;

    [NativeTypeName("uint64_t")]
    public ulong mem_usage;

    [NativeTypeName("enum gs_image_alpha_mode")]
    public gs_image_alpha_mode alpha_mode;

    [NativeTypeName("enum gs_color_space")]
    public gs_color_space space;

    public partial struct gs_image_file_internal
    {
    }
}
