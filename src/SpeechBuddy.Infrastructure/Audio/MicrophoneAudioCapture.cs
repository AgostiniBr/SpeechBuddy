using NAudio.Wave;

namespace SpeechBuddy.Infrastructure.Audio;

public class MicrophoneAudioCapture
{
    private readonly WaveIn _waveIn;

    public event EventHandler<byte[]>? AudioCaptured;

    public MicrophoneAudioCapture()
    {
        _waveIn = new WaveIn
        {
            WaveFormat = new WaveFormat(
                16000,
                16,
                1)
        };

        _waveIn.DataAvailable += OnDataAvailable;
    }

    private void OnDataAvailable(
        object? sender,
        WaveInEventArgs e)
    {
        var audio = new byte[e.BytesRecorded];

        Array.Copy(
            e.Buffer,
            audio,
            e.BytesRecorded);

        AudioCaptured?.Invoke(
            this,
            audio);
    }

    public void Start()
    {
        _waveIn.StartRecording();
    }

    public void Stop()
    {
        _waveIn.StopRecording();
    }
}
