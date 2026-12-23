using KiberStrazh.Core.Contracts;
using KiberStrazh.Core.DTOs.Telemetry;
using KiberStrazh.Infrastructure.Data.Models;
using KiberStrazh.Infrastructure.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KiberStrazh.Core.Services
{
    public class TelemetryService : ITelemetryService
    {
        private readonly IRepository repository;

        public TelemetryService(IRepository _repository)
        {
            repository = _repository;
        }

        public async Task SaveTelemetryAsync(string agentId, AgentTelemetryDto telemetry)
        {
            var telemetryRecord = new TelemetryRecord
            {
                RecordedAt = telemetry.RecordedAt,
                CpuPercent = telemetry.ResourceInfo.CpuUsagePercentage,
                LogicalProcessorCount = telemetry.ResourceInfo.LogicalProcessorCount,
                RamPercent = telemetry.ResourceInfo.TotalRam > 0
                ? (double)telemetry.ResourceInfo.UsedRam / telemetry.ResourceInfo.TotalRam * 100
                : 0,
                TotalRam = telemetry.ResourceInfo.TotalRam,
                AvailableRam = telemetry.ResourceInfo.AvailableRam,
                UsedRam = telemetry.ResourceInfo.UsedRam,
                DiskPercent = telemetry.ResourceInfo.TotalDiskSpace > 0
                ? (double)(telemetry.ResourceInfo.TotalDiskSpace - telemetry.ResourceInfo.AvailableDiskSpace)
                    / telemetry.ResourceInfo.TotalDiskSpace * 100
                : 0,
                TotalDiskSpace = telemetry.ResourceInfo.TotalDiskSpace,
                AvailableDiskSpace = telemetry.ResourceInfo.AvailableDiskSpace,
                DeviceAgentId = agentId,
            };

            await repository.AddAsync(telemetryRecord);

            foreach (var process in telemetry.Processes)
            {
                var processSnapshot = new ProcessSnapshot
                {
                    TelemetryRecordId = telemetryRecord.Id,
                    ProcessId = process.ProcessId,
                    ProcessName = process.ProcessName,
                    MemoryUsage = process.MemoryUsage,
                };

                await repository.AddAsync(processSnapshot);
            }

            foreach (var network in telemetry.Networks)
            {
                var networkRecord = new NetworkTelemetryRecord
                {
                    TelemetryRecordId = telemetryRecord.Id,
                    Name = network.Name,
                    Description = network.Description,
                    NetworkType = network.NetworkType,
                    Status = network.Status,
                    BytesReceived = network.BytesReceived,
                    BytesSent = network.BytesSent
                };

                await repository.AddAsync(networkRecord);
            }
            
            await repository.SaveChangesAsync();
        }
    }
}
