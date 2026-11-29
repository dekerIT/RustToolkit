using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace RustToolkit.Desktop.Models;

public sealed class TimerEntry : INotifyPropertyChanged
{
    private string _remainingText = string.Empty;
    private string _hoursText = "00";
    private string _minutesText = "00";
    private string _secondsText = "00";

    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public DateTimeOffset EndsAtUtc { get; set; }
    public bool TenMinuteAlertSent { get; set; }
    public bool ThreeMinuteAlertSent { get; set; }

    [JsonIgnore]
    public string HoursText
    {
        get => _hoursText;
        private set => SetField(ref _hoursText, value);
    }

    [JsonIgnore]
    public string MinutesText
    {
        get => _minutesText;
        private set => SetField(ref _minutesText, value);
    }

    [JsonIgnore]
    public string SecondsText
    {
        get => _secondsText;
        private set => SetField(ref _secondsText, value);
    }

    [JsonIgnore]
    public string RemainingText
    {
        get => _remainingText;
        private set
        {
            if (_remainingText == value)
            {
                return;
            }

            _remainingText = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public void UpdateRemaining(TimeSpan remaining)
    {
        if (remaining <= TimeSpan.Zero)
        {
            HoursText = "00";
            MinutesText = "00";
            SecondsText = "00";
            RemainingText = "Finished";
            return;
        }

        var seconds = (int)Math.Ceiling(remaining.TotalSeconds);
        var span = TimeSpan.FromSeconds(seconds);
        HoursText = $"{(int)span.TotalHours:00}";
        MinutesText = $"{span.Minutes:00}";
        SecondsText = $"{span.Seconds:00}";
        RemainingText = $"{HoursText}:{MinutesText}:{SecondsText}";
    }

    private void SetField(ref string field, string value, [CallerMemberName] string? propertyName = null)
    {
        if (field == value)
        {
            return;
        }

        field = value;
        OnPropertyChanged(propertyName);
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
