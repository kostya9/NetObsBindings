namespace ObsInterop;

public unsafe partial struct obs_runtime_module_info
{
    [NativeTypeName("struct obs_runtime_module_path")]
    public obs_runtime_module_path path_info;

    [NativeTypeName("enum obs_runtime_module_type")]
    public obs_runtime_module_type type;

    [NativeTypeName("const char *")]
    public sbyte* name;
}
