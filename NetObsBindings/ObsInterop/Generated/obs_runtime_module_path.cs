namespace ObsInterop;

public unsafe partial struct obs_runtime_module_path
{
    [NativeTypeName("const char *")]
    public sbyte* binary;

    [NativeTypeName("const char *")]
    public sbyte* data;
}
