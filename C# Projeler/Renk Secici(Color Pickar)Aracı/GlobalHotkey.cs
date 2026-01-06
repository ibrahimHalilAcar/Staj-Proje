using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace RenkSecici
{
    public class GlobalHotkey : IDisposable
    {
        private const int WM_HOTKEY = 0x0312;
        private const int HOTKEY_ID = 9000;
        private const uint MOD_CONTROL = 0x0002;
        private const uint VK_U = 0x55;

        private IntPtr _windowHandle;
        private HwndSource? _source;
        private bool _disposed = false;

        public event EventHandler? HotkeyPressed;

        public GlobalHotkey(Window window)
        {
            var helper = new WindowInteropHelper(window);
            _windowHandle = helper.Handle;
            
            if (_windowHandle == IntPtr.Zero)
            {
                window.SourceInitialized += Window_SourceInitialized;
            }
            else
            {
                InitializeHotkey();
            }
        }

        private void Window_SourceInitialized(object? sender, EventArgs e)
        {
            if (sender is Window window)
            {
                var helper = new WindowInteropHelper(window);
                _windowHandle = helper.Handle;
                InitializeHotkey();
            }
        }

        private void InitializeHotkey()
        {
            if (_windowHandle == IntPtr.Zero || _disposed) return;
            
            try
            {
                _source = HwndSource.FromHwnd(_windowHandle);
                if (_source != null)
                {
                    _source.AddHook(HwndHook);
                    var success = RegisterHotKey(_windowHandle, HOTKEY_ID, MOD_CONTROL, VK_U);
                    if (!success)
                    {
                        // Hotkey zaten kayıtlı olabilir, önce kaldır sonra tekrar kaydet
                        UnregisterHotKey(_windowHandle, HOTKEY_ID);
                        RegisterHotKey(_windowHandle, HOTKEY_ID, MOD_CONTROL, VK_U);
                    }
                }
            }
            catch
            {
                // Hata durumunda sessizce devam et
            }
        }

        private IntPtr HwndHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_HOTKEY && wParam.ToInt32() == HOTKEY_ID)
            {
                HotkeyPressed?.Invoke(this, EventArgs.Empty);
                handled = true;
            }
            return IntPtr.Zero;
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        public void Dispose()
        {
            if (_disposed) return;
            
            try
            {
                if (_windowHandle != IntPtr.Zero)
                {
                    UnregisterHotKey(_windowHandle, HOTKEY_ID);
                }
                _source?.RemoveHook(HwndHook);
                _source?.Dispose();
            }
            catch { }
            
            _disposed = true;
        }
    }
}

