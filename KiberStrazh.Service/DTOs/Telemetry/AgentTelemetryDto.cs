namespace KiberStrazh.Core.DTOs.Telemetry
{
    public class AgentTelemetryDto
    {
        public DateTime RecordedAt { get; set; }

        public SystemInfoDto SystemInfo { get; set; } 

        public ResourceInfoDto ResourceInfo { get; set; }

        public List<ProcessInfoDto> Processes { get; set; } = new List<ProcessInfoDto>();

        public List<NetworkInfoDto> Networks { get; set; } = new List<NetworkInfoDto>();
    }
}
