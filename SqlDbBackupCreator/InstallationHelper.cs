using Couiler;
using Serilog;
using System.Diagnostics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SqlDbBackupCreator;
public class InstallationHelper
{
    /// <summary>
    /// Installs the task in the windows task scheduler with execution everyday at 3 am local time
    /// </summary>
    /// <param name="args"></param>
    [Command("install")]
    public void Install(string[] args)
    {
        try
        {
            Log.Logger.Information("Install task...");

            var scriptPath = Path.Combine(Environment.CurrentDirectory, "InstallTask.ps1");

            var psi = new ProcessStartInfo()
            {
                FileName = "powershell.exe",
                Arguments = $"-NoProfile -ExecutionPolicy Bypass -File \"{scriptPath}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = Process.Start(psi);

            if (process == null)
            {
                Log.Logger.Error("Error: {error}", "Failed to start process");
                return;
            }

            var output = process.StandardOutput.ReadToEnd();
            var error = process.StandardError.ReadToEnd();
            process.WaitForExit();

            Log.Logger.Information("Output: {output}", output);

            if (string.IsNullOrEmpty(error))
                return;

            Log.Logger.Error("Error: {error}", error);
        }
        catch (Exception ex)
        {
            Log.Logger.Error(ex, "Failed to install task");
        }
    }
}
