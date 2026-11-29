using NAudio.Wave;

namespace SpeechBuddy.Infrastructure.Audio;

public class MicrophoneAudioCapture
{
    public WaveIn Create()
    {
        return new WaveIn
        {
            WaveFormat = new WaveFormat(
                16000,
                16,
                1)
        };
    }
}