namespace MouseAutoMove.Window.Tests;

/// <summary>A test that moves the real mouse. It only runs where MOUSEAUTOMOVE_REAL is 1, such as Windows Sandbox.</summary>
[AttributeUsage(AttributeTargets.Method)]
internal sealed class RealMouseFactAttribute : FactAttribute
{
    public RealMouseFactAttribute()
    {
        if (Environment.GetEnvironmentVariable("MOUSEAUTOMOVE_REAL") != "1")
            Skip = "It moves the real mouse.";
    }
}
