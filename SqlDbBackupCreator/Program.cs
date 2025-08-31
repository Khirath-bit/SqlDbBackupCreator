using Couiler;
using Serilog;

namespace SqlDbBackupCreator
{
    internal class Program : CouilerProgram
    {
        static void Main(string[] args)
        {
            SerilogHelper.SetupSerilog();
            Args(args);
        }

        [Command("help")]
        public void PrintHelp(string[] args)
        {
            Log.Logger.Information("Command List:");
            Log.Logger.Information("install - Installs the backup creator as windows task");
            Log.Logger.Information("run - Runs the backup creator and creates the next backup");
            Log.Logger.Information("help - Display this list");
            Log.Logger.Information("validate-settings - validates the {settingsFile}", "backupsettings.json");
        }
    }
}
