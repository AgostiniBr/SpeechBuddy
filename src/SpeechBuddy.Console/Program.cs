using SpeechBuddy.Console;

const string modelPath = @"D:\Agostini\SpeechBuddy\assets\models\vosk-model-small-pt-0.3";

var service = new SpeechRecognitionService(modelPath);

Console.WriteLine("SpeechBuddy");

Console.WriteLine("Listening...");

service.Start();
service.SpeechRecognized += (_, result) =>
{
    Console.WriteLine(result.Text);
};

Console.ReadLine();

service.Stop();