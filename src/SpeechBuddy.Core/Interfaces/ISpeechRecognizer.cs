using SpeechBuddy.Core.Models;

namespace SpeechBuddy.Core.Interfaces;

public interface ISpeechRecognizer
{
    event EventHandler<SpeechResult>? ResultRecognized;

    Task RecognizeAsync(
        ReadOnlyMemory<byte> audioData,
        CancellationToken cancellationToken = default);
}