using SpeechBuddy.Core.Models;
using SpeechBuddy.Infrastructure.Audio;
using SpeechBuddy.Infrastructure.Recognizers;

namespace SpeechBuddy.Console;

public class SpeechRecognitionService
{
    //--> DI
    private readonly MicrophoneAudioCapture _capture;
    private readonly VoskSpeechRecognizer _recognizer;

    //--> Constructor
    public SpeechRecognitionService(string modelPath)
    {
        _capture = new MicrophoneAudioCapture();
        _recognizer = new VoskSpeechRecognizer(modelPath);
        _capture.AudioCaptured += OnAudioCaptured;
    }

    public event EventHandler<SpeechResult>? SpeechRecognized;

    private async void OnAudioCaptured(object? sender, byte[] data)
    {
        try
        {
            var audio = new AudioData
            {
                Data = data,
                SampleRate = 16000,
                Channels = 1,
                Timestamp = DateTime.UtcNow
            };

            var result = await _recognizer.RecognizeAsync(audio);
            if (!string.IsNullOrWhiteSpace(result.Text)) { SpeechRecognized?.Invoke(this, result); }
        }
        catch (Exception) { }
    }

    public void Start()
    {
        try
        {
            _capture.Start();
        }
        catch (Exception) { }
    }

    public void Stop()
    {
        try
        {
            _capture.Stop();
        }
        catch (Exception) { }
    }
}