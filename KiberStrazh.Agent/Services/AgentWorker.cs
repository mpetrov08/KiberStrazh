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

        public AgentWorker(ILogger<AgentWorker> _logger)
        {
            logger = _logger;
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            throw new NotImplementedException();
        }
    }
}
