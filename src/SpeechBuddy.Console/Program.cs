using SpeechBuddy.Console;
using SpeechBuddy.Core.Interfaces;
using SpeechBuddy.Infrastructure.Audio;
using SpeechBuddy.Infrastructure.Recognizers;
using SpeechBuddy.Infrastructure.Text;
using SpeechBuddy.Platform.TextInjection;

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

//--> Instance VoiceCommandProcessor class
var commandProcessor = new VoiceCommandProcessor();

//--> Instance WindowsTextInjector class
ITextInjector injector = new WindowsTextInjector();

//--> Objects
string ultimoTexto = string.Empty;
bool modoDitado = false;

//--> Instance SpeechRecognitionService class
var service = new SpeechRecognitionService(modelPath);
Console.Clear();
Console.WriteLine("Programa on-line, fale algo: ");
service.SpeechRecognized += (_, result) =>
{
    var finalText = corrector.Apply(result.Text);

    if (finalText.Equals("ativar fala", StringComparison.OrdinalIgnoreCase))
    {
        if (!modoDitado)
        {
            modoDitado = true;
            Console.WriteLine("Modo ditado ativado");
            return;
        }
    }

    if (finalText.Equals("parar fala", StringComparison.OrdinalIgnoreCase))
    {
        modoDitado = false;
        Console.WriteLine("Modo ditado desativado");
        return;
    }

    if (commandProcessor.Process(finalText)) { return; }
    else
    {
        if (modoDitado)
        {
            if (finalText != ultimoTexto)
            {
                ultimoTexto = finalText;
                Console.SetCursorPosition(0, Console.CursorTop);
                Console.Write($"Reconhecendo: {finalText}          ");
                //injector.Inject(finalText);
            }
        }
    }
};

//--> Start recognition
service.Start();

//--> Console write result
Console.ReadLine();

//--> Stop recognition
service.Stop();