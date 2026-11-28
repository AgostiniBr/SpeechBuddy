namespace SpeechBuddy.Core.Interfaces;

public interface ISpeechEngine
{
    event EventHandler<string>? TextRecognized;

    Task StartAsync(CancellationToken cancellationToken = default);

    Task StopAsync(CancellationToken cancellationToken = default);
}