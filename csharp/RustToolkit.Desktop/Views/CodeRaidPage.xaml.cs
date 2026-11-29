using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using RustToolkit.Desktop.Services;
using Brush = System.Windows.Media.Brush;
using Color = System.Windows.Media.Color;

namespace RustToolkit.Desktop.Views;

public partial class CodeRaidPage : System.Windows.Controls.UserControl
{
    private readonly DispatcherTimer _countdown = new() { Interval = TimeSpan.FromSeconds(1) };
    private readonly DispatcherTimer _slot = new();
    private readonly List<ArchiveRow> _archive = [];
    private int _countdownLeft;
    private int _code;
    private double _seconds = 4.5;
    private bool _hold;
    private bool _notify;
    private bool _busy;

    public CodeRaidPage()
    {
        InitializeComponent();
        _countdown.Tick += Countdown_Tick;
        _slot.Tick += Slot_Tick;
        LiveScale.CenterX = 0;
        LiveScale.CenterY = 46;
    }

    private void Start_Click(object sender, RoutedEventArgs e)
    {
        var raw = SecondsBox.Text.Trim().Replace(',', '.');
        if (!double.TryParse(raw, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var seconds)
            || seconds < 0.5
            || seconds > 60)
        {
            SetupError.Text = "Enter the seconds as a number, for example 4.5.";
            return;
        }

        var startText = new string(StartBox.Text.Where(char.IsDigit).ToArray());
        if (startText.Length is 0 or > 4 || !int.TryParse(startText, out var start) || start > 9999)
        {
            SetupError.Text = "The first code is four digits, from 0000 to 9999.";
            return;
        }

        SetupError.Text = string.Empty;
        _seconds = seconds;
        _code = start;
        _notify = NotifyChoice.IsChecked == true;
        _hold = HoldChoice.IsChecked == true;
        _slot.Interval = TimeSpan.FromSeconds(_seconds);
        MissButton.Visibility = _hold ? Visibility.Visible : Visibility.Collapsed;
        RunHint.Text = _notify
            ? "The code is also in a Windows notification."
            : _hold
                ? "This code stays until you answer."
                : "Yellow is the code to type now.";
        SetupPanel.Visibility = Visibility.Collapsed;
        RunPanel.Visibility = Visibility.Visible;
        CodeStage.Visibility = Visibility.Collapsed;
        CountdownText.Visibility = Visibility.Visible;
        _countdownLeft = 3;
        CountdownText.Text = "3";
        _countdown.Start();
    }

    private void Countdown_Tick(object? sender, EventArgs e)
    {
        _countdownLeft--;
        if (_countdownLeft > 0)
        {
            CountdownText.Text = _countdownLeft.ToString();
            return;
        }

        _countdown.Stop();
        CountdownText.Visibility = Visibility.Collapsed;
        CodeStage.Visibility = Visibility.Visible;
        ShowCurrent();
    }

    private void ShowCurrent()
    {
        if (_code > 9999)
        {
            Stop_Click(this, new RoutedEventArgs());
            RunHint.Text = "Every code from the start through 9999 is in the archive.";
            return;
        }

        ResetLive();
        LiveCode.Text = _code.ToString("0000");
        if (_notify)
        {
            DesktopNotifier.Show("RustToolkit code", LiveCode.Text);
        }

        if (!_hold)
        {
            _slot.Start();
        }
    }

    private void Slot_Tick(object? sender, EventArgs e)
    {
        _slot.Stop();
        FinishCurrent(matched: false);
    }

    private void Matched_Click(object sender, RoutedEventArgs e)
    {
        if (CodeStage.Visibility != Visibility.Visible || _busy)
        {
            return;
        }

        _slot.Stop();
        FinishCurrent(matched: true);
    }

    private void Missed_Click(object sender, RoutedEventArgs e)
    {
        if (!_hold || CodeStage.Visibility != Visibility.Visible || _busy)
        {
            return;
        }

        FinishCurrent(matched: false);
    }

    private void FinishCurrent(bool matched)
    {
        _busy = true;
        var code = LiveCode.Text;
        var color = matched ? Color.FromRgb(61, 176, 98) : Color.FromRgb(224, 122, 114);
        var brush = new SolidColorBrush(color);
        _archive.Insert(0, new ArchiveRow($"{code}   {(matched ? "worked" : "miss")}", brush));
        ArchiveList.ItemsSource = null;
        ArchiveList.ItemsSource = _archive;

        if (_hold && !matched)
        {
            _code++;
            _busy = false;
            ShowCurrent();
            return;
        }

        var slide = new DoubleAnimation(0, 220, TimeSpan.FromMilliseconds(420))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn },
        };
        var shrink = new DoubleAnimation(1, 0.45, TimeSpan.FromMilliseconds(420));
        var tint = new ColorAnimation(color, TimeSpan.FromMilliseconds(420));
        slide.Completed += (_, _) =>
        {
            _busy = false;
            if (matched)
            {
                RunHint.Text = $"{code} worked. Press Stop, then Start, when you want another run.";
                ResetLive();
                LiveCode.Text = code;
                LiveBrush.Color = color;
                return;
            }

            _code++;
            ShowCurrent();
        };
        LiveShift.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, slide);
        LiveScale.BeginAnimation(ScaleTransform.ScaleXProperty, shrink);
        LiveScale.BeginAnimation(ScaleTransform.ScaleYProperty, shrink);
        LiveBrush.BeginAnimation(SolidColorBrush.ColorProperty, tint);
    }

    private void Stop_Click(object sender, RoutedEventArgs e)
    {
        _countdown.Stop();
        _slot.Stop();
        _busy = false;
        ResetLive();
        RunPanel.Visibility = Visibility.Collapsed;
        SetupPanel.Visibility = Visibility.Visible;
        StartBox.Text = Math.Min(_code, 9999).ToString("0000");
    }

    private void Page_Unloaded(object sender, RoutedEventArgs e)
    {
        _countdown.Stop();
        _slot.Stop();
    }

    private void ResetLive()
    {
        LiveShift.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, null);
        LiveScale.BeginAnimation(ScaleTransform.ScaleXProperty, null);
        LiveScale.BeginAnimation(ScaleTransform.ScaleYProperty, null);
        LiveBrush.BeginAnimation(SolidColorBrush.ColorProperty, null);
        LiveShift.X = 0;
        LiveScale.ScaleX = 1;
        LiveScale.ScaleY = 1;
        LiveBrush.Color = Color.FromRgb(224, 176, 61);
    }

    private sealed class ArchiveRow(string label, Brush brush)
    {
        public string Label { get; } = label;
        public Brush Brush { get; } = brush;
    }
}
