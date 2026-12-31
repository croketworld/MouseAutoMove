namespace MouseAutoMove.Window.Tests;

/// <summary>A test that moves the real mouse or opens the browser. It only runs where MOUSEAUTOMOVE_REAL is 1, such as Windows Sandbox or a machine of GitHub.</summary>
[AttributeUsage(AttributeTargets.Method)]
internal sealed class RealMouseFactAttribute : FactAttribute
{
    public RealMouseFactAttribute()
    {
        if (!OperatingSystem.IsWindows() || Environment.GetEnvironmentVariable("MOUSEAUTOMOVE_REAL") != "1")
            Skip = "It moves the real mouse or opens the browser: only in a Windows that is thrown away.";
    }
}
