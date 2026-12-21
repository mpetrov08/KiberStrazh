using KiberStrazh.Agent.Collectors;
using KiberStrazh.Agent.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KiberStrazh.Agent.Services
{
    public class AgentWorker : BackgroundService
    {
        private readonly ILogger<AgentWorker> logger;
        private readonly AgentOptions options;
        private readonly SystemInfoCollector systemInfoCollector;

        public AgentWorker(ILogger<AgentWorker> _logger, IOptions<AgentOptions> _options, SystemInfoCollector _systemInfoCollector)
        {
            logger = _logger;
            options = _options.Value;
            systemInfoCollector = _systemInfoCollector;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            logger.LogInformation("KiberStrazh Agent started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                var systemInfo = systemInfoCollector.Collect();

                logger.LogInformation(
                    "Machine: {MachineName}, OS: {OperatingSystem}, Version: {OsVersion}, Architecture: {Architecture}",
                    systemInfo.MachineName,
                    systemInfo.OperatingSystem,
                    systemInfo.OsVersion,
                    systemInfo.Architecture);

                try
                {
                    await Task.Delay(
                        TimeSpan.FromSeconds(options.CollectionIntervalSeconds), stoppingToken);
                }
                catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
            }

            logger.LogInformation("KiberStrazh Agent stopped");
        }
    }
}
