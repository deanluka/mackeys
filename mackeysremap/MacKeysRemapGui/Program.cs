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
        using var mutex = new Mutex(true, MutexName, out bool createdNew);
        if (!createdNew)
        {
            // Another instance is already running.
            // /tray (Task Scheduler) exits silently; a normal launch tells the running instance to show.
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

        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
        GC.KeepAlive(mutex);
    }
}
