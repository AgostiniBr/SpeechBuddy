namespace SpeechBuddy.Core.Interfaces;

public interface ISpeechEngine
{
    event EventHandler<string>? TextRecognized;

    Task StartAsync();

    Task StopAsync();
}