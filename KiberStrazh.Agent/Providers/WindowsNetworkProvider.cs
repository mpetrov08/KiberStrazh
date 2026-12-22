using KiberStrazh.Agent.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace KiberStrazh.Agent.Providers
{
    public class WindowsNetworkProvider : INetworkProvider
    {
        public List<NetworkInfo> Collect()
        {
            var networks= new List<NetworkInfo>();

            foreach (var network in NetworkInterface.GetAllNetworkInterfaces())
            {
                var statistics = network.GetIPStatistics();

                networks.Add(new NetworkInfo
                {
                    Name = network.Name,
                    Description = network.Description,
                    NetworkType = network.NetworkInterfaceType.ToString(),
                    Status = network.OperationalStatus.ToString(),
                    BytesReceived = statistics.BytesReceived,
                    BytesSent = statistics.BytesSent
                });
            }

            return networks;
        }
    }
}
