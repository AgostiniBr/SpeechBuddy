using System.Text.Json;
using SpeechBuddy.Core.Interfaces;
using SpeechBuddy.Core.Models;
using Vosk;

namespace SpeechBuddy.Infrastructure.Recognizers;

public class VoskSpeechRecognizer : ISpeechRecognizer
{
    public event EventHandler<SpeechResult>? ResultRecognized;

    private readonly Model _model;

    public VoskSpeechRecognizer(string modelPath)
    {
        Vosk.Vosk.SetLogLevel(0);

        _model = new Model(modelPath);
    }

    public async Task<SpeechResult> RecognizeAsync(
        AudioData audioData,
        CancellationToken cancellationToken = default)
    {
        using var recognizer =
            new VoskRecognizer(_model, audioData.SampleRate);

        recognizer.AcceptWaveform(audioData.Data,
                                  audioData.Data.Length);

        var json = recognizer.FinalResult();

        using var document = JsonDocument.Parse(json);

        var text =
            document.RootElement
                .GetProperty("text")
                .GetString() ?? string.Empty;

        var result = new SpeechResult
        {
            Text = text,
            Timestamp = DateTime.UtcNow
        };

        ResultRecognized?.Invoke(this, result);

        return await Task.FromResult(result);
    }
}