using KiberStrazh.Agent.Models;
using KiberStrazh.Agent.Providers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KiberStrazh.Agent.Collectors
{
    public class ProcessCollector
    {
        private readonly IProcessProvider provider;

        public ProcessCollector(IProcessProvider _provider)
        {
            provider = _provider;
        }

        public List<ProcessInfo> Collect()
        {
            return provider.Collect();
        }
    }
}
