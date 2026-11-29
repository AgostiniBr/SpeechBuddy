using SpeechBuddy.Console;
using SpeechBuddy.Core.Interfaces;
using SpeechBuddy.Infrastructure.Audio;
using SpeechBuddy.Infrastructure.Recognizers;
using SpeechBuddy.Infrastructure.Text;

//--> Path model language
const string modelPath = @"D:\Agostini\SpeechBuddy\assets\models\vosk-model-small-pt-0.3";

//--> Console message
Console.WriteLine("SpeechBuddy");
Console.WriteLine("Listening...");

//--> Instance MicrophoneAudioCapture class
var capture = new MicrophoneAudioCapture();

//--> Instance VoskSpeechRecognizer class using DI
ISpeechRecognizer recognizer = new VoskSpeechRecognizer(modelPath);

//--> Instance RecognitionPostProcessor class 
var postProcessor = new RecognitionPostProcessor();

//--> Instance SpeechRecognitionService class
var service = new SpeechRecognitionService(modelPath);
service.SpeechRecognized += (_, result) =>
{
    var finalText = postProcessor.Process(result.Text);
    Console.SetCursorPosition(0, Console.CursorTop);
    Console.Write($"Reconhecendo: {result.Text}          ");
};

//--> Start recognition
service.Start();

//--> Console write result
Console.ReadLine();

//--> Stop recognition
service.Stop();