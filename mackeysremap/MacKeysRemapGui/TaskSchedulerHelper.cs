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

            // Create task: elevated, no battery restrictions, 10s logon delay (Fast Startup)
            var psArgs = $"-Command \"$t = New-ScheduledTask -Action (New-ScheduledTaskAction -Execute '{exePath}' -Argument '/tray' -WorkingDirectory '{appDir}') -Trigger (New-ScheduledTaskTrigger -AtLogOn -Delay (New-TimeSpan -Seconds 10)) -Settings (New-ScheduledTaskSettings -RunLevel Highest -DisallowStartIfOnBatteries:$false -StopIfGoingOnBatteries:$false -AllowStartIfOnBatteries:$true -StartWhenAvailable -DontStartIfOnBatteries:$false); Register-ScheduledTask -TaskName '{TaskName}' -InputObject $t -Force\"";
            var create = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "powershell",
                    Arguments = psArgs,
                    UseShellExecute = true,
                    Verb = "runas",
                    CreateNoWindow = true
                }
            };
            create.Start();
            create.WaitForExit();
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
