using System.Runtime.InteropServices;
using System.Windows;

namespace KefkaSays.App.Services;

public sealed class WindowsKeyboardGameTextSender : IGameTextSender
{
    private const uint InputKeyboard = 1;
    private const uint KeyEventKeyUp = 0x0002;
    private const int ClipboardRetryCount = 10;
    private static readonly TimeSpan ClipboardRetryDelay = TimeSpan.FromMilliseconds(50);
    private static readonly TimeSpan PasteReadyDelay = TimeSpan.FromMilliseconds(120);
    private static readonly TimeSpan PasteKeyDelay = TimeSpan.FromMilliseconds(35);
    private const ushort ControlKey = 0x11;
    private const ushort VKey = 0x56;

    private static readonly IReadOnlyDictionary<string, ushort> VirtualKeys = new Dictionary<string, ushort>(StringComparer.OrdinalIgnoreCase)
    {
        ["Enter"] = 0x0D,
        ["Escape"] = 0x1B,
        ["Tab"] = 0x09,
        ["Space"] = 0x20,
        ["Backspace"] = 0x08,
        ["Delete"] = 0x2E,
        ["Left"] = 0x25,
        ["Up"] = 0x26,
        ["Right"] = 0x27,
        ["Down"] = 0x28
    };

    public Task SendKeyAsync(string key, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!VirtualKeys.TryGetValue(key, out var virtualKey))
        {
            throw new InvalidOperationException($"Unsupported game text key '{key}'.");
        }

        SendKeyboardInput(
            CreateKeyboardInput(virtualKey, 0),
            CreateKeyboardInput(virtualKey, KeyEventKeyUp));
        return Task.CompletedTask;
    }

    public async Task SendTextAsync(string text, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var dispatcher = Application.Current?.Dispatcher;
        if (dispatcher is not null && !dispatcher.CheckAccess())
        {
            var operation = dispatcher.InvokeAsync(() => SendTextFromDispatcherAsync(text, cancellationToken));
            await (await operation.Task.ConfigureAwait(false)).ConfigureAwait(false);
            return;
        }

        await SendTextFromDispatcherAsync(text, cancellationToken);
    }

    private static async Task SendTextFromDispatcherAsync(string text, CancellationToken cancellationToken)
    {
        await SetClipboardTextWithRetryAsync(text, cancellationToken);
        await Task.Delay(PasteReadyDelay, cancellationToken);
        await SendPasteAsync(cancellationToken);
    }

    private static async Task SetClipboardTextWithRetryAsync(string text, CancellationToken cancellationToken)
    {
        Exception? lastException = null;
        for (var attempt = 1; attempt <= ClipboardRetryCount; attempt++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                Clipboard.SetText(text);
                return;
            }
            catch (Exception exception)
            {
                lastException = exception;
                if (attempt == ClipboardRetryCount)
                {
                    break;
                }

                await Task.Delay(ClipboardRetryDelay, cancellationToken);
            }
        }

        throw new InvalidOperationException("Could not write game text to the clipboard.", lastException);
    }

    private static async Task SendPasteAsync(CancellationToken cancellationToken)
    {
        SendKeyboardInput(CreateKeyboardInput(ControlKey, 0));
        await Task.Delay(PasteKeyDelay, cancellationToken);
        SendKeyboardInput(CreateKeyboardInput(VKey, 0));
        await Task.Delay(PasteKeyDelay, cancellationToken);
        SendKeyboardInput(CreateKeyboardInput(VKey, KeyEventKeyUp));
        await Task.Delay(PasteKeyDelay, cancellationToken);
        SendKeyboardInput(CreateKeyboardInput(ControlKey, KeyEventKeyUp));
    }

    private static void SendKeyboardInput(params Input[] inputs)
    {
        var sent = SendInput((uint)inputs.Length, inputs, GetNativeInputSize());
        if (sent != inputs.Length)
        {
            var error = Marshal.GetLastWin32Error();
            throw new InvalidOperationException(
                $"SendInput sent {sent} of {inputs.Length} keyboard inputs. LastWin32Error={error}.");
        }
    }

    public static int GetNativeInputSize() => Marshal.SizeOf<Input>();

    private static Input CreateKeyboardInput(ushort virtualKey, uint flags) =>
        new()
        {
            Type = InputKeyboard,
            Union = new InputUnion
            {
                Keyboard = new KeyboardInput
                {
                    VirtualKey = virtualKey,
                    Flags = flags
                }
            }
        };

    [DllImport("user32.dll", SetLastError = true)]
    private static extern uint SendInput(uint cInputs, Input[] pInputs, int cbSize);

    [StructLayout(LayoutKind.Sequential)]
    private struct Input
    {
        public uint Type;
        public InputUnion Union;
    }

    [StructLayout(LayoutKind.Explicit)]
    private struct InputUnion
    {
        [FieldOffset(0)]
        public MouseInput Mouse;

        [FieldOffset(0)]
        public KeyboardInput Keyboard;

        [FieldOffset(0)]
        public HardwareInput Hardware;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct KeyboardInput
    {
        public ushort VirtualKey;
        public ushort ScanCode;
        public uint Flags;
        public uint Time;
        public nint ExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MouseInput
    {
        public int X;
        public int Y;
        public uint MouseData;
        public uint Flags;
        public uint Time;
        public nint ExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct HardwareInput
    {
        public uint Message;
        public ushort ParamL;
        public ushort ParamH;
    }
}
