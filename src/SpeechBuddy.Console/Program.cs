using NAudio.Wave;
using Vosk;

Console.WriteLine("SpeechBuddy");
Console.WriteLine("Listening...");
Console.WriteLine();

Vosk.Vosk.SetLogLevel(0);

var modelPath =
    @"D:\Agostini\SpeechBuddy\assets\models\vosk-model-small-pt-0.3";

var model = new Model(modelPath);

var recognizer =
    new VoskRecognizer(model, 16000.0f);

using var microphone = new WaveIn
{
    WaveFormat = new WaveFormat(
        16000,
        16,
        1)
};

microphone.DataAvailable += (_, e) =>
{
    if (recognizer.AcceptWaveform(
            e.Buffer,
            e.BytesRecorded))
    {
        Console.WriteLine(
            recognizer.Result());
    }
};

microphone.StartRecording();

Console.WriteLine(
    "Fale algo. ENTER para encerrar.");

Console.ReadLine();

microphone.StopRecording();