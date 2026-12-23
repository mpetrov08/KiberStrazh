using KiberStrazh.Core.DTOs.Telemetry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KiberStrazh.Core.Contracts
{
    public interface ITelemetryService
    {
        Task SaveTelemetryAsync(string agentId, AgentTelemetryDto telemetry);
    }
}
