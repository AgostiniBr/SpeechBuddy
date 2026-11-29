using SpeechBuddy.Core.Interfaces;
using SpeechBuddy.Core.Models;
using System.Text.Json;
using Vosk;

namespace SpeechBuddy.Infrastructure.Recognizers;

public class VoskSpeechRecognizer : ISpeechRecognizer
{
    //--> DI
    public event EventHandler<SpeechResult>? ResultRecognized;
    private readonly VoskRecognizer _recognizer;

    //--> Constructor
    public VoskSpeechRecognizer(string modelPath)
    {
        Vosk.Vosk.SetLogLevel(0);
        var model = new Model(modelPath);
        _recognizer = new VoskRecognizer(model, 16000.0f);
    }

    public Task<SpeechResult> RecognizeAsync(AudioData audioData, CancellationToken cancellationToken = default)
    {
        try
        {
            Task<SpeechResult> Retorno = null;

            if (_recognizer.AcceptWaveform(audioData.Data, audioData.Data.Length))
            {
                var json = _recognizer.Result();
                using var document = JsonDocument.Parse(json);
                var text = document.RootElement.GetProperty("text").GetString() ?? string.Empty;
                var result = new SpeechResult
                {
                    Text = text,
                    Timestamp = DateTime.UtcNow
                };
                ResultRecognized?.Invoke(this, result);
                Retorno = Task.FromResult(result);
            }
            else
            {
                var json = _recognizer.PartialResult();

                using var document = JsonDocument.Parse(json);

                if (document.RootElement.TryGetProperty("partial", out var partial))
                {
                    var text = partial.GetString() ?? string.Empty;

                    Retorno = Task.FromResult(
                        new SpeechResult
                        {
                            Text = text,
                            Timestamp = DateTime.UtcNow
                        });
                }
            }

            return Retorno;
        }
        catch (Exception) { return Task.FromResult(new SpeechResult()); }
    }
}