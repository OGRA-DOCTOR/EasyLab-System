using Microsoft.Extensions.Configuration;
using System;
using System.IO;

namespace EasyLab.Client.Desktop.Services
{
    public static class ClientConfiguration
    {
        private static IConfigurationRoot? _config;

        public static IConfigurationRoot Configuration
        {
            get
            {
                if (_config != null) return _config;
                var basePath = AppContext.BaseDirectory;
                _config = new ConfigurationBuilder()
                    .SetBasePath(basePath)
                    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                    .Build();
                return _config;
            }
        }

        public static string GetApiBaseUrl() => Configuration["Api:BaseUrl"] ?? "http://localhost:5000/";

        public static string GetSqlitePath()
        {
            var configured = Configuration["Database:SqlitePath"];
            if (!string.IsNullOrWhiteSpace(configured)) return configured!;
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var folder = Path.Combine(appData, "EasyLab");
            Directory.CreateDirectory(folder);
            return Path.Combine(folder, "EasyLab_Local.db");
        }

        public static string GetSyncServerUrl() => Configuration["Sync:ServerUrl"] ?? "http://localhost:5000/api/sync";
    }
}


