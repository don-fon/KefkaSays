using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using KefkaSays.Core.Models;
using KefkaSays.Core.Services;

namespace KefkaSays.App.Services;

public sealed class GlobalInputService : IDisposable
{
    private const int WhKeyboardLl = 13;
    private const int WmKeyDown = 0x0100;
    private const int WmSysKeyDown = 0x0104;
    private const int VkPageUp = 0x21;
    private const int VkPageDown = 0x22;
    private const int LlkhfRepeat = 0x40000000;

    private readonly HotkeyInputFilter _filter;
    private readonly LowLevelKeyboardProc _hookProc;
    private nint _hookHandle;
    private bool _disposed;

    public GlobalInputService(HotkeyInputFilter filter)
    {
        _filter = filter;
        _hookProc = HookCallback;
    }

    public event EventHandler<InputSide>? InputSubmitted;

    public void Start()
    {
        if (_hookHandle != nint.Zero)
        {
            return;
        }

        using var process = Process.GetCurrentProcess();
        using var module = process.MainModule;
        var moduleHandle = module is null ? nint.Zero : GetModuleHandle(module.ModuleName);
        _hookHandle = SetWindowsHookEx(WhKeyboardLl, _hookProc, moduleHandle, 0);
        if (_hookHandle == nint.Zero)
        {
            throw new Win32Exception(Marshal.GetLastWin32Error(), "Failed to install low-level keyboard hook.");
        }
    }

    public void Stop()
    {
        if (_hookHandle == nint.Zero)
        {
            return;
        }

        UnhookWindowsHookEx(_hookHandle);
        _hookHandle = nint.Zero;
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        Stop();
        _disposed = true;
    }

    private nint HookCallback(int nCode, nint wParam, nint lParam)
    {
        if (nCode >= 0 && (wParam == WmKeyDown || wParam == WmSysKeyDown))
        {
            var data = Marshal.PtrToStructure<KbdLlHookStruct>(lParam);
            var keyName = data.VkCode switch
            {
                VkPageUp => "PageUp",
                VkPageDown => "PageDown",
                _ => ""
            };

            if (!string.IsNullOrEmpty(keyName) &&
                _filter.TryTranslate(keyName, isKeyDown: true, IsRepeat(data.Flags), out var side))
            {
                InputSubmitted?.Invoke(this, side);
            }
        }

        return CallNextHookEx(_hookHandle, nCode, wParam, lParam);
    }

    private static bool IsRepeat(int flags) => (flags & LlkhfRepeat) == LlkhfRepeat;

    private delegate nint LowLevelKeyboardProc(int nCode, nint wParam, nint lParam);

    [StructLayout(LayoutKind.Sequential)]
    private readonly struct KbdLlHookStruct
    {
        public readonly int VkCode;
        public readonly int ScanCode;
        public readonly int Flags;
        public readonly int Time;
        public readonly nint ExtraInfo;
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern nint SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, nint hMod, uint dwThreadId);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool UnhookWindowsHookEx(nint hhk);

    [DllImport("user32.dll")]
    private static extern nint CallNextHookEx(nint hhk, int nCode, nint wParam, nint lParam);

    [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern nint GetModuleHandle(string? lpModuleName);
}
