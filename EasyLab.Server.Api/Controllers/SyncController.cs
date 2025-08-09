using Dotmim.Sync;
using Dotmim.Sync.SqlServer;
using Dotmim.Sync.Web.Server;
using EasyLab.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace EasyLab.Server.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SyncController : ControllerBase
    {
        private readonly IConfiguration _config;

        public SyncController(IConfiguration config)
        {
            _config = config;
        }

        [HttpPost]
        public async Task<IActionResult> HandleSync()
        {
            var connectionString = _config.GetConnectionString("DefaultConnection")!;

            var serverProvider = new SqlSyncProvider(connectionString);
            var tables = new[] { "Patients","Tests","Orders","OrderLines","Invoices","InventoryItems","ReferenceRanges" };

            var options = new SyncOptions { BatchDirectory = Path.Combine(Path.GetTempPath(), "easylab_sync_batches") };
            var setup = new SyncSetup(tables);
            var webServerAgent = new WebServerAgent(serverProvider, setup, options);
            await webServerAgent.HandleRequestAsync(HttpContext);
            return new EmptyResult();
        }
    }
}


