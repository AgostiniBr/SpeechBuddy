using NAudio.Wave;

namespace SpeechBuddy.Infrastructure.Audio;

public class MicrophoneAudioCapture
{
    //--> DI
    private readonly WaveIn _waveIn;
    public event EventHandler<byte[]>? AudioCaptured;

    //--> Constructor
    public MicrophoneAudioCapture()
    {
        _waveIn = new WaveIn { WaveFormat = new WaveFormat(16000, 16, 1) };
        _waveIn.DataAvailable += OnDataAvailable;
    }

    private void OnDataAvailable(object? sender, WaveInEventArgs e)
    {
        try
        {
            var audio = new byte[e.BytesRecorded];
            Array.Copy(e.Buffer, audio, e.BytesRecorded);
            AudioCaptured?.Invoke(this, audio);
        }
        catch (Exception) { }
    }

    public void Start()
    {
        try
        {
            _waveIn.StartRecording();
        }
        catch (Exception) { }
    }

    public void Stop()
    {
        try
        {
            _waveIn.StopRecording();
        }
        catch (Exception) { }
    }
}
