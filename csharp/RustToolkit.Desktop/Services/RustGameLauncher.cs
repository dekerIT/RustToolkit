using System.Diagnostics;

namespace RustToolkit.Desktop.Services;

public static class RustGameLauncher
{
    public static bool IsRunning()
    {
        try
        {
            return Process.GetProcessesByName("RustClient").Length > 0;
        }
        catch (Exception exception) when (exception is InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            return false;
        }
    }

    public static void Launch()
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = "steam://rungameid/252490",
            UseShellExecute = true,
        });
    }
}
