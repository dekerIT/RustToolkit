using System.Windows;

namespace RustToolkit.Desktop.Views;

public partial class SettingsPage : System.Windows.Controls.UserControl
{
    private bool _initialized;

    public SettingsPage(
        bool startWithWindows,
        bool keepAwakeEnabled,
        bool showRaidAlarm,
        bool showRaidNotifications,
        bool launchRustOnRaid,
        string raidSoundPath,
        string rocketLabel,
        string c4Label,
        string explosiveAmmoLabel)
    {
        InitializeComponent();
        StartupCheckBox.IsChecked = startWithWindows;
        KeepAwakeCheckBox.IsChecked = keepAwakeEnabled;
        RaidAlarmCheckBox.IsChecked = showRaidAlarm;
        RaidNotificationCheckBox.IsChecked = showRaidNotifications;
        LaunchRustCheckBox.IsChecked = launchRustOnRaid;
        SoundPathBox.Text = raidSoundPath;
        RocketLabelBox.Text = rocketLabel;
        C4LabelBox.Text = c4Label;
        ExplosiveAmmoLabelBox.Text = explosiveAmmoLabel;
        _initialized = true;
    }

    public event Action<bool>? StartupSettingChanged;
    public event Action<bool>? KeepAwakeSettingChanged;
    public event Action? RaidSettingsChanged;

    public bool ShowRaidAlarm => RaidAlarmCheckBox.IsChecked == true;
    public bool ShowRaidNotifications => RaidNotificationCheckBox.IsChecked == true;
    public bool LaunchRustOnRaid => LaunchRustCheckBox.IsChecked == true;
    public string RaidSoundPath => SoundPathBox.Text.Trim();
    public string RocketLabel => LabelOrDefault(RocketLabelBox.Text, "Rockets");
    public string C4Label => LabelOrDefault(C4LabelBox.Text, "C4");
    public string ExplosiveAmmoLabel => LabelOrDefault(ExplosiveAmmoLabelBox.Text, "Explosive ammo");

    public void SetStartupEnabled(bool enabled)
    {
        _initialized = false;
        StartupCheckBox.IsChecked = enabled;
        _initialized = true;
    }

    public void SetKeepAwakeEnabled(bool enabled)
    {
        _initialized = false;
        KeepAwakeCheckBox.IsChecked = enabled;
        _initialized = true;
    }

    private void StartupCheckBox_Changed(object sender, RoutedEventArgs e)
    {
        if (_initialized)
        {
            StartupSettingChanged?.Invoke(StartupCheckBox.IsChecked == true);
        }
    }

    private void KeepAwakeCheckBox_Changed(object sender, RoutedEventArgs e)
    {
        if (_initialized)
        {
            KeepAwakeSettingChanged?.Invoke(KeepAwakeCheckBox.IsChecked == true);
        }
    }

    private void RaidSetting_Changed(object sender, RoutedEventArgs e) => SaveRaidSettings();

    private void RaidText_LostFocus(object sender, RoutedEventArgs e) => SaveRaidSettings();

    private void BrowseSound_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Filter = "Sound (*.wav, *.mp3)|*.wav;*.mp3",
            CheckFileExists = true,
        };
        if (dialog.ShowDialog() == true)
        {
            SoundPathBox.Text = dialog.FileName;
            SaveRaidSettings();
        }
    }

    private void ClearSound_Click(object sender, RoutedEventArgs e)
    {
        SoundPathBox.Text = "";
        SaveRaidSettings();
    }

    private void SaveRaidSettings()
    {
        if (!_initialized)
        {
            return;
        }

        RocketLabelBox.Text = RocketLabel;
        C4LabelBox.Text = C4Label;
        ExplosiveAmmoLabelBox.Text = ExplosiveAmmoLabel;
        RaidSettingsChanged?.Invoke();
    }

    private static string LabelOrDefault(string value, string fallback)
    {
        var trimmed = value.Trim();
        return trimmed.Length == 0 ? fallback : trimmed;
    }
}
