namespace KiberStrazh.Core.DTOs.Telemetry
{
    public class ProcessInfoDto
    {
        public int ProcessId { get; set; }

        public string ProcessName { get; set; }

        public long MemoryUsage { get; set; }
    }
}
