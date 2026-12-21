using KiberStrazh.Agent.Models;
using KiberStrazh.Agent.Providers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KiberStrazh.Agent.Collectors
{
    public class ResourceCollector
    {
        private readonly IResourceProvider provider;

        public ResourceCollector()
        {
            if (OperatingSystem.IsWindows())
            {
                provider = new WindowsResourceInfoProvider();
            }
            else
            {
                throw new PlatformNotSupportedException(
                    "This operating system is not supported yet.");
            }
        }

        public ResourceInfo Collect()
        {
            return provider.Collect();
        }
    }
}
