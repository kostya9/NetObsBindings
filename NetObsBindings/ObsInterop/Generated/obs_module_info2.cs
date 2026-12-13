namespace ObsInterop;

public unsafe partial struct obs_module_info2
{
    [NativeTypeName("const char *")]
    public sbyte* bin_path;

    [NativeTypeName("const char *")]
    public sbyte* data_path;

    [NativeTypeName("const char *")]
    public sbyte* name;

    [NativeTypeName("enum obs_runtime_module_type")]
    public obs_runtime_module_type type;
}
