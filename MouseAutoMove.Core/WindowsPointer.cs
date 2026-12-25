using System.Drawing;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MouseAutoMove.Core;

/// <summary>The mouse pointer of Windows.</summary>
[SupportedOSPlatform("windows")]
public sealed partial class WindowsPointer : IPointer
{
    private const int ScreenWidth = 0;
    private const int ScreenHeight = 1;

    /// <inheritdoc/>
    public Rectangle? Screen
    {
        get
        {
            var area = new Rectangle(0, 0, GetSystemMetrics(ScreenWidth), GetSystemMetrics(ScreenHeight));
            return area.IsEmpty ? null : area;
        }
    }

    /// <inheritdoc/>
    public Point? Position => GetCursorPos(out var position) ? position : null;

    /// <inheritdoc/>
    public bool TryMove(Point position) => SetCursorPos(position.X, position.Y);

    [LibraryImport("user32.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GetCursorPos(out Point position);

    [LibraryImport("user32.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool SetCursorPos(int x, int y);

    [LibraryImport("user32.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static partial int GetSystemMetrics(int index);
}
