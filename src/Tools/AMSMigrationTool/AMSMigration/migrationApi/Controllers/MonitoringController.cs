using Azure.Identity;
using Azure.ResourceManager.Media;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using shared;
using shared.Models;
using shared.Services;
using System.Xml;

namespace migrationApi.Controllers
{
    [Route("api/monitoring")]
    [ApiController]
    [Authorize(Policy = "ApiKeyPolicy")]
    public class MonitoringController : Controller
    {
        private readonly IMonitoringService _monitoringService;
        private readonly ILogger<MonitoringController> _logger;

        public MonitoringController(IMonitoringService monitoringService, ILogger<MonitoringController> logger)
        {
            _monitoringService = monitoringService;
            _logger = logger;
        }

        /// <summary>
        /// Generate a migration status report
        /// </summary>
        /// <returns>A CSV file</returns>
        [HttpGet]
        [Route("migration-status")]
        [ProducesResponseType(typeof(string), 200)]
        public async Task<IActionResult> GetMigrationStatus()
        {
            try { 
                var data = await _monitoringService.GetMigrationStatus();
                return new CsvResult([.. data], $"migration_data.csv");
            } catch(Exception ex)
            {
                _logger.LogError(ex, "Error creating migration status report: {message}", ex.Message);

                return Problem(ex.Message);
            }
        }

        /// <summary>
        /// Generate a migration errors report
        /// </summary>
        /// <returns>A CSV file</returns>
        [HttpGet]
        [Route("migration-errors")]
        [ProducesResponseType(typeof(string), 200)]
        public async Task<IActionResult> GetMigrationErrors()
        {
            try
            {
                var data = await _monitoringService.GetMigrationErrors();
                return new CsvResult([.. data], $"migration_error_data.csv");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating migration status report: {message}", ex.Message);
                return Problem(ex.Message);
            }
        }

        /// <summary>
        /// Generate report with the migration stats
        /// </summary>
        /// <param name="top"></param>
        /// <returns>A CSV file</returns>
        [HttpGet]
        [Route("migration-stats")]
        [ProducesResponseType(typeof(string), 200)]
        public async Task<IActionResult> GetMigrationStats(int top)
        {
            try
            {
                var data = await _monitoringService.GetMigrationStats(top);

                return new CsvResult([..data], $"migration_stats.csv");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting migration stats: {message}", ex.Message);

                return Problem(ex.Message);
            }
        }
    }
}
