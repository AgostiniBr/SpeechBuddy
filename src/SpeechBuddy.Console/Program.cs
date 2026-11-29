using SpeechBuddy.Core.Interfaces;
using SpeechBuddy.Core.Models;
using SpeechBuddy.Infrastructure.Recognizers;

Console.WriteLine("SpeechBuddy");
Console.WriteLine("Primeiro teste");
Console.WriteLine();

ISpeechRecognizer recognizer = new VoskSpeechRecognizer();

var audioData = new AudioData
{
    Data = Array.Empty<byte>(),
    Channels = 1,
    SampleRate = 16000,
    Timestamp = DateTime.UtcNow
};

var result = await recognizer.RecognizeAsync(audioData);

Console.WriteLine($"Resultado: {result.Text}");

Console.WriteLine();
Console.WriteLine("Pressione ENTER para sair.");

Console.ReadLine();