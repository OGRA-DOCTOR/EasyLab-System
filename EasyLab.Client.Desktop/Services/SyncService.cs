using Dotmim.Sync;
using Dotmim.Sync.Sqlite;
using Dotmim.Sync.Web.Client;
using Microsoft.Data.Sqlite;
using System;
using System.IO;
using System.Threading.Tasks;

namespace EasyLab.Client.Desktop.Services
{
    public class SyncService
    {
        public async Task<SyncResult> SyncAsync()
        {
            var serverUrl = ClientConfiguration.GetSyncServerUrl();
            var localDbPath = ClientConfiguration.GetSqlitePath();
            var connectionString = new SqliteConnectionStringBuilder
            {
                DataSource = localDbPath
            }.ToString();

            Directory.CreateDirectory(Path.GetDirectoryName(localDbPath)!);

            var clientProvider = new SqliteSyncProvider(connectionString);
            var remoteOrchestrator = new WebRemoteOrchestrator(serverUrl);

            var tables = new[] { "Patients","Tests","Orders","OrderLines","Invoices","InventoryItems","ReferenceRanges" };

            var options = new SyncOptions { BatchDirectory = Path.Combine(Path.GetTempPath(), "easylab_client_batches") };
            var agent = new SyncAgent(clientProvider, remoteOrchestrator, options);
            return await agent.SynchronizeAsync(tables);
        }
    }
}


