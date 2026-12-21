using KiberStrazh.Agent.Models;
using KiberStrazh.Agent.Providers;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace KiberStrazh.Agent.Collectors
{
    public class SystemInfoCollector
    {
        private readonly ISystemInfoProvider provider;

        public SystemInfoCollector(ISystemInfoProvider _provider)
        {
            provider = _provider;
        }

        public SystemInfo Collect()
        {
            return provider.Collect();
        }
    }
}