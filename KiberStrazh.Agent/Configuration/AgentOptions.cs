using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KiberStrazh.Agent.Configuration
{
    public class AgentOptions
    {
        public const string SectionName = "Agent";

        public string ApiBaseUrl { get; set; } = "";

        public int CollectionIntervalSeconds { get; set; } = 30;
    }
}
