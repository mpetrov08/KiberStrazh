using KiberStrazh.Agent.Collectors;
using KiberStrazh.Agent.Configuration;
using KiberStrazh.Agent.Models;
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
        private readonly ResourceCollector resourceCollector;
        private readonly ProcessCollector processCollector;
        private readonly NetworkCollector networkCollector;
        private readonly AgentApiClient agentApiClient;
        private readonly AgentTokenStore agentTokenStore;
        private readonly AgentPairingService agentPairingService;

        public AgentWorker(ILogger<AgentWorker> _logger, 
            IOptions<AgentOptions> _options, 
            SystemInfoCollector _systemInfoCollector,
            ResourceCollector _resourceCollector,
            ProcessCollector _processCollector,
            NetworkCollector _networkCollector,
            AgentApiClient _agentApiClient,
            AgentTokenStore _agentTokenStore,
            AgentPairingService _agentPairingService)
        {
            logger = _logger;
            options = _options.Value;
            systemInfoCollector = _systemInfoCollector;
            resourceCollector = _resourceCollector;
            processCollector = _processCollector;
            networkCollector = _networkCollector;
            agentApiClient = _agentApiClient;
            agentTokenStore = _agentTokenStore;
            agentPairingService = _agentPairingService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            logger.LogInformation("KiberStrazh Agent started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    bool isPaired = await agentPairingService.EnsurePairedAsync(stoppingToken);

                    if (isPaired)
                    {
                        logger.LogInformation("Agent successfully paired.");
                        break;
                    }

                    logger.LogInformation("Waiting for administrator approval...");

                    await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) 
                {
                    break;
                }
                catch (HttpRequestException ex)
                {
                    logger.LogWarning(ex, "Unable to contact pairing API. Retrying in 15 seconds.");
                    await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);
                }
            }

            if (stoppingToken.IsCancellationRequested)
            {
                return;
            }

            string? token = agentTokenStore.GetToken();

            if (string.IsNullOrWhiteSpace(token))
            {
                logger.LogError("Agent token was not found. Telemetry cannot be sent.");
                return;
            }

            while (!stoppingToken.IsCancellationRequested)
            {
                var systemInfo = systemInfoCollector.Collect();
                var resources = resourceCollector.Collect();
                var processes = processCollector.Collect();
                var networks = networkCollector.Collect();

                var telemetry = new AgentTelemetry
                {
                    RecordedAt = DateTime.UtcNow,
                    SystemInfo = systemInfo,
                    ResourceInfo = resources,
                    Processes = processes,
                    Networks = networks
                };

                try
                {
                    await agentApiClient.SendTelemetryAsync(telemetry, token, stoppingToken);

                    logger.LogInformation("Telemetry sent successfully.");
                }
                catch (HttpRequestException ex)
                {
                    logger.LogWarning(ex, "Failed to send telemetry to API.");
                }

                logger.LogInformation(
                    "Machine: {MachineName}, OS: {OperatingSystem}, Version: {OsVersion}, Architecture: {Architecture}",
                    systemInfo.MachineName,
                    systemInfo.OperatingSystem,
                    systemInfo.OsVersion,
                    systemInfo.Architecture);

                logger.LogInformation(
                 "RAM: {UsedRam:F2} GB / {TotalRam:F2} GB | Disk: {AvailableDisk:F2} GB available / {TotalDisk:F2} GB",
                 resources.UsedRam / 1024.0 / 1024 / 1024,
                 resources.TotalRam / 1024.0 / 1024 / 1024,
                 resources.AvailableDiskSpace / 1024.0 / 1024 / 1024,
                 resources.TotalDiskSpace / 1024.0 / 1024 / 1024);

                logger.LogInformation(
                    "CPU Usage: {CpuUsage:F1}% | Logical Processors: {Processors}",
                    resources.CpuUsagePercentage,
                    resources.LogicalProcessorCount);


                logger.LogInformation(
                    "Currently running processes: {ProcessCount}",
                    processes.Count);


                foreach (var network in networks)
                {
                    logger.LogInformation(
                        "Network: {Name}, Type: {Type}, Status: {Status}, Received: {Received}, Sent: {Sent}",
                        network.Name,
                        network.NetworkType,
                        network.Status,
                        network.BytesReceived,
                        network.BytesSent);
                }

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
