namespace SpeechBuddy.Core.Models;

public class AudioData
{
    public byte[] Data { get; set; } = [];

    public int SampleRate { get; set; }

    public int Channels { get; set; }

    public DateTime Timestamp { get; set; }
}