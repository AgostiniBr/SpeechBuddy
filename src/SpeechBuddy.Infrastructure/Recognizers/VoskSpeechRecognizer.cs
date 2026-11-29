using SpeechBuddy.Core.Interfaces;
using SpeechBuddy.Core.Models;

namespace SpeechBuddy.Infrastructure.Recognizers;

public class VoskSpeechRecognizer : ISpeechRecognizer
{
    public event EventHandler<SpeechResult>? ResultRecognized;

    public Task<SpeechResult> RecognizeAsync(AudioData audioData, CancellationToken cancellationToken = default)
    {
        var result = new SpeechResult
        {
            Text = "Speech recognition not implemented yet.",
            Timestamp = DateTime.UtcNow
        };

        ResultRecognized?.Invoke(this, result);

        return Task.FromResult(result);
    }
}