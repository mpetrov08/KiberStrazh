namespace KiberStrazh.Core.DTOs.Telemetry
{
    public class ResourceInfoDto
    {
        public long TotalRam { get; set; }

        public long AvailableRam { get; set; }

        public long UsedRam { get; set; }

        public long TotalDiskSpace { get; set; }

        public long AvailableDiskSpace { get; set; }

        public float CpuUsagePercentage { get; set; }

        public int LogicalProcessorCount { get; set; }
    }
}
