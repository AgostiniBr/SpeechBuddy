namespace SpeechBuddy.Core.Interfaces;

public interface IAudioCapture
{
    event EventHandler<byte[]>? AudioCaptured;

    Task StartAsync(CancellationToken cancellationToken = default);

    Task StopAsync(CancellationToken cancellationToken = default);
}