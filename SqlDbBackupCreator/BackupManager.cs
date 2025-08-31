using System.Data;
using Couiler;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Identity.Client;
using Newtonsoft.Json;
using Serilog;

namespace SqlDbBackupCreator;
public class BackupManager
{
    /// <summary>
    /// Runs the actual backup
    /// </summary>
    /// <param name="args"></param>
    [Command("run")]
    public void Run(string[] args)
    {
        if (!ValSettings())
        {
            Log.Logger.Error("Failed to validate settings - cancel backup");
            return;
        }

        var settings = JsonConvert.DeserializeObject<BackupSettings>(File.ReadAllText("backupsettings.json"))!;

        var connectionString = settings.Connection;
        using var connection = new SqlConnection(connectionString);

        foreach (var backup in settings.Backups)
        {
            connection.ChangeDatabase(backup.Db);

            connection.Execute($"""
                                BACKUP DATABASE {backup.Db}
                TO DISK = '{Path.Combine(backup.BackupDirectoryPath, backup.Db, $"{backup.Db}-{DateTime.Now}.bak")}';
                """);
        }
    }

    /// <summary>
    /// Validates the backupsettings.json file
    /// </summary>
    /// <param name="args"></param>
    [Command("validate-settings")]
    public void ValidateSettings(string[] args)
    {
        ValSettings();
    }

    /// <summary>
    /// Validation logic for backupsettings.json
    /// </summary>
    /// <returns>True = valid and all dbs are reachable</returns>
    private bool ValSettings()
    {
        try
        {
            var settings = JsonConvert.DeserializeObject<BackupSettings>(File.ReadAllText("backupsettings.json"))!;

            var connectionString = settings.Connection;
            using var connection = new SqlConnection(connectionString);

            if (connection.State != ConnectionState.Open)
            {
                Log.Logger.Error("Failed to connect to {connstring}", connectionString);
                return false;
            }

            if (settings.Backups.Count == 0)
            {
                Log.Logger.Error("No backups have been defined.");
                return false;
            }

            foreach (var backup in settings.Backups)
            {
                if (!Directory.Exists(backup.BackupDirectoryPath))
                {
                    Log.Logger.Error("Backup path {path} does not exist", backup.BackupDirectoryPath);
                    return false;
                }

                try
                {
                    connection.ChangeDatabase(backup.Db);
                }
                catch (Exception e)
                {
                    Log.Logger.Error(e, "Cant reach db {db}", backup.Db);
                    return false;
                }
            }

            return true;
        }
        catch (Exception e)
        {
            Log.Logger.Error(e, "Failed to validate settings - invalid");
            return false;
        }
    }
}
