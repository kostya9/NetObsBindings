using System.Runtime.InteropServices;

namespace ObsInterop;

public static unsafe partial class ObsImageFile
{
    [DllImport("obs", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    public static extern void gs_image_file_ex_init([NativeTypeName("gs_image_file_ex_t *")] gs_image_file_ex* image, [NativeTypeName("const char *")] sbyte* file, [NativeTypeName("enum gs_image_alpha_mode")] gs_image_alpha_mode alpha_mode);

    [DllImport("obs", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    public static extern void gs_image_file_ex_free([NativeTypeName("gs_image_file_ex_t *")] gs_image_file_ex* image);

    [DllImport("obs", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    public static extern void gs_image_file_ex_init_texture([NativeTypeName("gs_image_file_ex_t *")] gs_image_file_ex* image);

    [DllImport("obs", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("bool")]
    public static extern byte gs_image_file_ex_tick([NativeTypeName("gs_image_file_ex_t *")] gs_image_file_ex* image, [NativeTypeName("uint64_t")] ulong elapsed_time_ns);

    [DllImport("obs", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    public static extern void gs_image_file_ex_update_texture([NativeTypeName("gs_image_file_ex_t *")] gs_image_file_ex* image);
}
