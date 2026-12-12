using System;
using System.IO;
using System.Runtime.InteropServices;

namespace MacKeysRemapGui;

static class Program
{
    private const string MutexName = @"Local\MacKeysRemap_SingleInstance";
    internal const string ShowMessageName = "MacKeysRemap_ShowWindow";
    private static readonly IntPtr HWND_BROADCAST = new(0xFFFF);
    private const uint SMTO_ABORTIFHUNG = 0x0002;

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    private static extern IntPtr RegisterWindowMessage(string lpString);

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    private static extern IntPtr SendMessageTimeout(IntPtr hWnd, uint Msg, UIntPtr wParam, IntPtr lParam, uint fuFlags, uint uTimeout, out UIntPtr lpdwResult);

    [STAThread]
    static void Main()
    {
        string earlyLogPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "MacKeysRemap_early.log");
        void EarlyLog(string msg)
        {
            try
            {
                File.AppendAllText(earlyLogPath, $"[{DateTime.Now:HH:mm:ss.fff}] {msg}{Environment.NewLine}");
            }
            catch { }
        }

        try
        {
            EarlyLog("Main() entered");
            using var mutex = new Mutex(true, MutexName, out bool createdNew);
            EarlyLog($"Mutex created, createdNew={createdNew}");
            if (!createdNew)
            {
                EarlyLog("Another instance running, exiting");
                bool isTray = Environment.GetCommandLineArgs().Contains("/tray");
                if (!isTray)
                {
                    IntPtr msg = RegisterWindowMessage(ShowMessageName);
                    if (msg != IntPtr.Zero)
                    {
                        SendMessageTimeout(HWND_BROADCAST, (uint)msg, UIntPtr.Zero, IntPtr.Zero,
                            SMTO_ABORTIFHUNG, 1000, out _);
                    }
                }
                return;
            }

            EarlyLog("Calling ApplicationConfiguration.Initialize()");
            ApplicationConfiguration.Initialize();
            EarlyLog("Calling Application.Run(new MainForm())");
            Application.Run(new MainForm());
            EarlyLog("Application.Run returned");
            GC.KeepAlive(mutex);
        }
        catch (Exception ex)
        {
            EarlyLog($"FATAL EXCEPTION: {ex.GetType().Name}: {ex.Message}");
            EarlyLog($"Stack: {ex.StackTrace}");
        }
    }
}
