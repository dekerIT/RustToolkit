namespace RustToolkit.Desktop.Services;

public static class DesktopNotifier
{
    public static event Action<string, string>? Requested;

    public static void Show(string title, string text) => Requested?.Invoke(title, text);
}
