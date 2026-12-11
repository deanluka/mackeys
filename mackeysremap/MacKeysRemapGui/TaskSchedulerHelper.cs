using System;
using System.Diagnostics;
using System.IO;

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
        // If started from task scheduler, don't create/update task
        if (IsStartedFromTaskScheduler())
            return;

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
                // Task exists — update WorkingDirectory and Delay
                UpdateTaskSettings(appDir);
                return;
            }

            // Create task (no power condition)
            var create = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "schtasks",
                    Arguments = $"/Create /TN \"{TaskName}\" /TR \"\\\"{exePath}\\\" /tray\" /SC ONLOGON /RL HIGHEST /F",
                    UseShellExecute = true,
                    Verb = "runas",
                    CreateNoWindow = true
                }
            };
            create.Start();
            create.WaitForExit();

            // Set WorkingDirectory and Delay on newly created task
            UpdateTaskSettings(appDir);
        }
        catch { }
    }

    private static void UpdateTaskSettings(string appDir)
    {
        try
        {
            var ps = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "powershell",
                    Arguments = $"-Command \"$t = Get-ScheduledTask -TaskName '{TaskName}'; $t.Actions[0].WorkingDirectory = '{appDir}'; $t.Triggers[0].Delay = 'PT10S'; Set-ScheduledTask -InputObject $t\"",
                    UseShellExecute = true,
                    Verb = "runas",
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
                    UseShellExecute = true,
                    Verb = "runas",
                    CreateNoWindow = true
                }
            };
            remove.Start();
            remove.WaitForExit();
        }
        catch { }
    }
}
