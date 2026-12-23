namespace KiberStrazh.Core.DTOs.Telemetry
{
    public class NetworkInfoDto
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public string NetworkType { get; set; }

        public string Status { get; set; }

        public long BytesReceived { get; set; }

        public long BytesSent { get; set; }
    }
}
