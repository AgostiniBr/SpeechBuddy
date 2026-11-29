using System.Runtime.InteropServices;
using SpeechBuddy.Core.Interfaces;

namespace SpeechBuddy.Platform.TextInjection;

public class WindowsTextInjector : ITextInjector
{
    public void Inject(string text)
    {
        foreach (char c in text)
        {
            INPUT[] inputs =
            {
                CreateKeyDown(c),
                CreateKeyUp(c)
            };

            SendInput(
                (uint)inputs.Length,
                inputs,
                Marshal.SizeOf<INPUT>());
        }

        InjectSpace();
    }

    private static void InjectSpace()
    {
        INPUT[] inputs =
        {
            CreateKeyDown(' '),
            CreateKeyUp(' ')
        };

        SendInput(
            (uint)inputs.Length,
            inputs,
            Marshal.SizeOf<INPUT>());
    }

    private static INPUT CreateKeyDown(char c)
    {
        return new INPUT
        {
            type = 1,
            U = new InputUnion
            {
                ki = new KEYBDINPUT
                {
                    wScan = c,
                    dwFlags = 0x0004
                }
            }
        };
    }

    private static INPUT CreateKeyUp(char c)
    {
        return new INPUT
        {
            type = 1,
            U = new InputUnion
            {
                ki = new KEYBDINPUT
                {
                    wScan = c,
                    dwFlags = 0x0004 | 0x0002
                }
            }
        };
    }

    [DllImport("user32.dll")]
    private static extern uint SendInput(
        uint nInputs,
        INPUT[] pInputs,
        int cbSize);

    [StructLayout(LayoutKind.Sequential)]
    private struct INPUT
    {
        public uint type;
        public InputUnion U;
    }

    [StructLayout(LayoutKind.Explicit)]
    private struct InputUnion
    {
        [FieldOffset(0)]
        public KEYBDINPUT ki;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct KEYBDINPUT
    {
        public ushort wVk;
        public ushort wScan;
        public uint dwFlags;
        public uint time;
        public IntPtr dwExtraInfo;
    }
}