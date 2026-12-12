using System;
using System.Diagnostics;

namespace MacKeysRemapGui;

public static class TaskSchedulerHelper
{
    private const string TaskName = "MacKeysRemap";

    public static bool IsStartedFromTaskScheduler()
    {
        try
        {
            return Environment.GetCommandLineArgs().Contains("/tray");
        }
        catch
        {
            return false;
        }
    }

    public static void EnsureTaskExists()
    {
        // Only create task if it doesn't exist. Never touch existing task.
        try
        {
            string exePath = System.Windows.Forms.Application.ExecutablePath;
            string appDir = Path.GetDirectoryName(exePath) ?? "";

            // Check if task exists
            var check = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "schtasks",
                    Arguments = $"/Query /TN \"{TaskName}\" /FO LIST",
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };
            check.Start();
            check.WaitForExit();

            if (check.ExitCode == 0)
            {
                // Task exists — leave it alone
                return;
            }

            // Create task: elevated, no battery restrictions, 10s logon delay
            // WorkingDirectory set via PowerShell after creation (schtasks doesn't support it directly)
            var createArgs = $"/Create /TN \"{TaskName}\" /TR \"\\\"{exePath}\\\" /tray\" /SC ONLOGON /RL HIGHEST /F";
            var create = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "schtasks",
                    Arguments = createArgs,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };
            create.Start();
            create.WaitForExit();

            // Set WorkingDirectory, Delay, and battery settings via PowerShell (elevated since app is already admin)
            var psArgs = $"-Command \"$t = Get-ScheduledTask -TaskName '{TaskName}'; $t.Actions[0].WorkingDirectory = '{appDir}'; $t.Triggers[0].Delay = 'PT10S'; $t.Settings.StopIfGoingOnBatteries = $false; $t.Settings.DisallowStartIfOnBatteries = $false; $t.Settings.StartWhenAvailable = $true; Set-ScheduledTask -InputObject $t\"";
            var ps = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "powershell",
                    Arguments = psArgs,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };
            ps.Start();
            ps.WaitForExit();
        }
        catch { }
    }

    public static void RemoveTask()
    {
        try
        {
            var remove = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "schtasks",
                    Arguments = $"/Delete /TN \"{TaskName}\" /F",
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };
            remove.Start();
            remove.WaitForExit();
        }
        catch { }
    }
}
