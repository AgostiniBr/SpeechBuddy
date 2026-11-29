using SpeechBuddy.Core.Models;

namespace SpeechBuddy.Core.Interfaces;

public interface ISpeechRecognizer
{
    event EventHandler<SpeechResult>? ResultRecognized;

    Task<SpeechResult> RecognizeAsync(AudioData audioData, CancellationToken cancellationToken = default);
}