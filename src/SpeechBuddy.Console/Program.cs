using SpeechBuddy.Console;
using SpeechBuddy.Core.Interfaces;
using SpeechBuddy.Infrastructure.Audio;
using SpeechBuddy.Infrastructure.Recognizers;
using SpeechBuddy.Infrastructure.Text;

//--> Path model language
var modelPath = Path.GetFullPath(
    Path.Combine(
    "..",
    "..",
    "..",
    "..",
    "..",
    "assets",
    "models",
    "vosk-model-small-pt-0.3"));

//--> Path Dictionary Corrector
var dictionaryPath = Path.GetFullPath(
    Path.Combine(
        "..",
        "..",
        "..",
        "..",
        "..",
        "assets",
        "dictionaries",
        "pt-BR.json"));
var corrector = new DictionaryCorrectionService(dictionaryPath);

//--> Console message
Console.WriteLine("SpeechBuddy");
Console.WriteLine("Listening...");

//--> Instance MicrophoneAudioCapture class
var capture = new MicrophoneAudioCapture();

//--> Instance VoskSpeechRecognizer class using DI
ISpeechRecognizer recognizer = new VoskSpeechRecognizer(modelPath);

//--> Instance SpeechRecognitionService class
string ultimoTexto = string.Empty;
var service = new SpeechRecognitionService(modelPath);
Console.Clear();
Console.WriteLine("Programa on-line, fale algo: ");
service.SpeechRecognized += (_, result) =>
{
    var finalText = corrector.Apply(result.Text);
    if (finalText != ultimoTexto)
    {
        ultimoTexto = finalText;
        if (finalText.Equals("limpar tela")) 
        {
            Console.Clear();
            Console.WriteLine("Programa on-line, fale algo: ");
            Console.WriteLine("Caso queira começar uma nova frase diga 'Limpar tela'");
        }
        else
        {
            Console.SetCursorPosition(0, Console.CursorTop);
            Console.Write($"Reconhecendo: {result.Text}          ");
        }   
    }
};

//--> Start recognition
service.Start();

//--> Console write result
Console.ReadLine();

//--> Stop recognition
service.Stop();