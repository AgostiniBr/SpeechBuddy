public class VoiceCommandProcessor
{
    public bool Process(string text)
    {
        switch (text.ToLowerInvariant())
        {
            case "limpar tela":
                Console.Clear();
                return true;

            case "sair":
                Environment.Exit(0);
                return true;
        }

        return false;
    }
}