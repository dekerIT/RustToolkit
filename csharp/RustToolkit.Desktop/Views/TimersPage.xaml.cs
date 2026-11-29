using System.Windows;
using System.Windows.Controls;
using TextBox = System.Windows.Controls.TextBox;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using System.IO;
using RustToolkit.Desktop.Models;
using RustToolkit.Desktop.Services;

namespace RustToolkit.Desktop.Views;

public partial class TimersPage : System.Windows.Controls.UserControl
{
    private readonly CountdownTimerService _timerService;
    private bool _isAnimating;

    public TimersPage(CountdownTimerService timerService)
    {
        InitializeComponent();
        _timerService = timerService;
        TimerList.ItemsSource = timerService.Timers;
        UpdateNameHint();
    }

    private async void AddTimer_Click(object sender, RoutedEventArgs e)
    {
        if (_isAnimating)
        {
            return;
        }

        ErrorText.Visibility = Visibility.Collapsed;
        NormalizeDigit(HoursBox, 99);
        NormalizeDigit(MinutesBox, 59);
        NormalizeDigit(SecondsBox, 59);
        var duration = new TimeSpan(
            int.Parse(HoursBox.Text),
            int.Parse(MinutesBox.Text),
            int.Parse(SecondsBox.Text));

        TimerEntry created;
        try
        {
            created = _timerService.Add(TimerNameBox.Text, duration);
        }
        catch (ArgumentException exception)
        {
            ShowError(exception.Message);
            return;
        }
        catch (Exception exception) when (
            exception is IOException or UnauthorizedAccessException)
        {
            ShowError($"Could not save the timer: {exception.Message}");
            return;
        }

        await PlayCreateAnimationAsync(created);
    }

    private async Task PlayCreateAnimationAsync(TimerEntry created)
    {
        _isAnimating = true;
        AddButton.IsEnabled = false;

        await Dispatcher.InvokeAsync(() => { }, DispatcherPriority.Loaded);
        if (TimerList.ItemContainerGenerator.ContainerFromItem(created) is UIElement card)
        {
            card.Opacity = 0;
            var reveal = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(520))
            {
                BeginTime = TimeSpan.FromMilliseconds(160),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
            };
            card.BeginAnimation(OpacityProperty, reveal);
        }

        var transform = ComposerRoot.RenderTransform as TranslateTransform ?? new TranslateTransform();
        ComposerRoot.RenderTransform = transform;
        var ease = new CubicEase { EasingMode = EasingMode.EaseIn };
        transform.BeginAnimation(
            TranslateTransform.YProperty,
            new DoubleAnimation(0, 150, TimeSpan.FromMilliseconds(520)) { EasingFunction = ease });
        ComposerRoot.BeginAnimation(
            OpacityProperty,
            new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(520)) { EasingFunction = ease });

        await Task.Delay(520);

        transform.BeginAnimation(TranslateTransform.YProperty, null);
        ComposerRoot.BeginAnimation(OpacityProperty, null);
        transform.Y = 0;
        ComposerRoot.Opacity = 0;
        HoursBox.Text = "00";
        MinutesBox.Text = "00";
        SecondsBox.Text = "00";
        TimerNameBox.Clear();
        UpdateNameHint();

        await Task.Delay(750);

        var appear = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(380))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
        };
        ComposerRoot.BeginAnimation(OpacityProperty, appear);
        await Task.Delay(380);
        ComposerRoot.BeginAnimation(OpacityProperty, null);
        ComposerRoot.Opacity = 1;
        AddButton.IsEnabled = true;
        _isAnimating = false;
    }

    private void RemoveTimer_Click(object sender, RoutedEventArgs e)
    {
        if (sender is System.Windows.Controls.Button { Tag: Guid id })
        {
            try
            {
                _timerService.Remove(id);
            }
            catch (Exception exception) when (
                exception is IOException or UnauthorizedAccessException)
            {
                System.Windows.MessageBox.Show(
                    $"Could not save timer changes:\n{exception.Message}",
                    "RustToolkit timers",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }
    }

    private void DigitBox_GotFocus(object sender, RoutedEventArgs e)
    {
        if (sender is TextBox box)
        {
            box.Dispatcher.BeginInvoke(box.SelectAll);
        }
    }

    private void DigitBox_LostFocus(object sender, RoutedEventArgs e)
    {
        if (sender is TextBox box)
        {
            NormalizeDigit(box, ReferenceEquals(box, HoursBox) ? 99 : 59);
        }
    }

    private void DigitBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        e.Handled = e.Text.Any(character => !char.IsDigit(character));
    }

    private void TimerNameBox_TextChanged(object sender, TextChangedEventArgs e) => UpdateNameHint();

    private void UpdateNameHint()
    {
        NameHint.Visibility = string.IsNullOrEmpty(TimerNameBox.Text)
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    private static void NormalizeDigit(TextBox box, int maximum)
    {
        var value = int.TryParse(box.Text, out var parsed) ? parsed : 0;
        value = Math.Clamp(value, 0, maximum);
        box.Text = value.ToString("00");
    }

    private void ShowError(string message)
    {
        ErrorText.Text = message;
        ErrorText.Visibility = Visibility.Visible;
    }
}
