using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Media;
using System.Text;
using System.Windows.Media;

namespace RustToolkit.Desktop.Services;

public sealed class AlarmService : IDisposable
{
    private readonly SoundPlayer _builtInPlayer;
    private SoundPlayer? _customPlayer;
    private MediaPlayer? _media;
    private bool _loopMedia;
    private bool _audioAvailable;
    private bool _disposed;

    public AlarmService()
    {
        _builtInPlayer = new SoundPlayer(CreateSirenFile());
        try
        {
            _builtInPlayer.Load();
            _audioAvailable = true;
        }
        catch (Exception exception) when (
            exception is IOException or InvalidOperationException or Win32Exception)
        {
            Trace.TraceError($"Could not load the alarm sound: {exception}");
        }
    }

    public bool IsActive { get; private set; }

    public event Action? Stopped;

    public void Start(string? customSoundPath)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        StopPlayback();
        IsActive = true;
        if (!TryPlayCustom(customSoundPath))
        {
            PlayBuiltIn();
        }
    }

    public void Stop()
    {
        if (!IsActive)
        {
            return;
        }

        IsActive = false;
        StopPlayback();
        Stopped?.Invoke();
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        Stop();
        StopPlayback();
        _builtInPlayer.Dispose();
        _customPlayer?.Dispose();
        _disposed = true;
    }

    private bool TryPlayCustom(string? path)
    {
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            return false;
        }

        try
        {
            if (Path.GetExtension(path).Equals(".wav", StringComparison.OrdinalIgnoreCase))
            {
                _customPlayer?.Dispose();
                _customPlayer = new SoundPlayer(path);
                _customPlayer.PlayLooping();
                return true;
            }

            _loopMedia = true;
            _media = new MediaPlayer();
            _media.MediaEnded += Media_Ended;
            _media.MediaFailed += Media_Failed;
            _media.Open(new Uri(path, UriKind.Absolute));
            _media.Play();
            return true;
        }
        catch (Exception exception) when (
            exception is IOException
                or InvalidOperationException
                or Win32Exception
                or NotSupportedException
                or UriFormatException
                or UnauthorizedAccessException)
        {
            Trace.TraceError($"Could not play the custom alarm sound: {exception}");
            StopCustomPlayback();
            return false;
        }
    }

    private void Media_Ended(object? sender, EventArgs e)
    {
        if (!_loopMedia || _media is null)
        {
            return;
        }

        _media.Position = TimeSpan.Zero;
        _media.Play();
    }

    private void Media_Failed(object? sender, ExceptionEventArgs e)
    {
        Trace.TraceError($"Could not play the custom alarm sound: {e.ErrorException}");
        StopCustomPlayback();
        if (IsActive)
        {
            PlayBuiltIn();
        }
    }

    private void PlayBuiltIn()
    {
        if (_audioAvailable)
        {
            try
            {
                _builtInPlayer.PlayLooping();
                return;
            }
            catch (Exception exception) when (
                exception is IOException or InvalidOperationException or Win32Exception)
            {
                _audioAvailable = false;
                Trace.TraceError($"Could not play the alarm sound: {exception}");
            }
        }

        try
        {
            SystemSounds.Exclamation.Play();
        }
        catch (Exception exception) when (exception is InvalidOperationException or Win32Exception)
        {
            Trace.TraceError($"Could not play the fallback alarm sound: {exception}");
        }
    }

    private void StopPlayback()
    {
        StopCustomPlayback();
        try
        {
            _builtInPlayer.Stop();
        }
        catch (Exception exception) when (exception is InvalidOperationException or Win32Exception)
        {
            Trace.TraceError($"Could not stop the alarm sound: {exception}");
        }
    }

    private void StopCustomPlayback()
    {
        _loopMedia = false;
        try
        {
            _customPlayer?.Stop();
        }
        catch (Exception exception) when (exception is InvalidOperationException or Win32Exception)
        {
            Trace.TraceError($"Could not stop the custom alarm sound: {exception}");
        }

        if (_media is null)
        {
            return;
        }

        _media.MediaEnded -= Media_Ended;
        _media.MediaFailed -= Media_Failed;
        _media.Stop();
        _media.Close();
        _media = null;
    }

    private static string CreateSirenFile()
    {
        var directory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "RustToolkit");
        Directory.CreateDirectory(directory);

        var path = Path.Combine(directory, "alarm-tone.wav");
        if (File.Exists(path))
        {
            return path;
        }

        const int sampleRate = 22050;
        const double durationSeconds = 1.4;
        const int bitsPerSample = 16;
        var sampleCount = (int)(sampleRate * durationSeconds);
        var dataLength = sampleCount * sizeof(short);

        using var stream = File.Create(path);
        using var writer = new BinaryWriter(stream, Encoding.ASCII);
        writer.Write(Encoding.ASCII.GetBytes("RIFF"));
        writer.Write(36 + dataLength);
        writer.Write(Encoding.ASCII.GetBytes("WAVE"));
        writer.Write(Encoding.ASCII.GetBytes("fmt "));
        writer.Write(16);
        writer.Write((short)1);
        writer.Write((short)1);
        writer.Write(sampleRate);
        writer.Write(sampleRate * bitsPerSample / 8);
        writer.Write((short)(bitsPerSample / 8));
        writer.Write((short)bitsPerSample);
        writer.Write(Encoding.ASCII.GetBytes("data"));
        writer.Write(dataLength);

        for (var index = 0; index < sampleCount; index++)
        {
            var time = index / (double)sampleRate;
            var sweep = 720 + 300 * Math.Sin(2 * Math.PI * 0.9 * time);
            var pulse = 0.68 + 0.32 * Math.Sin(2 * Math.PI * 2.2 * time);
            var sample = (short)(short.MaxValue * 0.42 * pulse * Math.Sin(2 * Math.PI * sweep * time));
            writer.Write(sample);
        }

        return path;
    }
}
