using System;
using System.Configuration;
using System.IO;

namespace ConstructionAppClient
{
    internal static class ClientSettings
    {
        public static string DatabasePath => RequiredPath("DatabasePath");
        public static string PhotoDirectory => RequiredPath("PhotoDirectory");
        public static string OleDbProvider => ConfigurationManager.AppSettings["OleDbProvider"] ?? "Microsoft.ACE.OLEDB.16.0";
        public static string HubUrl => ConfigurationManager.AppSettings["SignalRHubUrl"] ?? "https://localhost:7071/notificationHub";
        public static string NotificationKey => ConfigurationManager.AppSettings["NotificationSigningKey"];

        private static string RequiredPath(string key)
        {
            string value = Environment.GetEnvironmentVariable("CONSTRUCTION_" + key.ToUpperInvariant())
                ?? ConfigurationManager.AppSettings[key];
            if (string.IsNullOrWhiteSpace(value) || !Path.IsPathRooted(value))
                throw new ConfigurationErrorsException("Set " + key + " in the client App.config to an absolute path. All application instances must use the same database and photo directory.");
            return Path.GetFullPath(value);
        }
    }
}
