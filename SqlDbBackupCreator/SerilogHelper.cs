using Microsoft.Extensions.Configuration;
using Serilog;

namespace SqlDbBackupCreator;
internal static class SerilogHelper
{
    internal static void SetupSerilog()
    {
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .Build();

        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .CreateLogger();
    }
}
