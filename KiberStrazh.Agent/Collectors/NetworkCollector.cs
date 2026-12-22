using KiberStrazh.Agent.Models;
using KiberStrazh.Agent.Providers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KiberStrazh.Agent.Collectors
{
    public class NetworkCollector 
    {
        private readonly INetworkProvider networkProvider;

        public NetworkCollector(INetworkProvider _networkProvider)
        {
            networkProvider = _networkProvider;
        }

        public List<NetworkInfo> Collect()
        {
            return networkProvider.Collect();
        }
    }
}
