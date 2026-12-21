using KiberStrazh.Agent.Models;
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
        public SystemInfo Collect()
        {
            return new SystemInfo
            {
                MachineName = Environment.MachineName,
                OperatingSystem = GetOperatingSystem(),
                OsVersion = Environment.OSVersion.Version.ToString(),
                Architecture = RuntimeInformation.OSArchitecture.ToString()
            };
        }

        private string GetOperatingSystem()
        {
            using var key = Registry.LocalMachine.OpenSubKey(
                @"SOFTWARE\Microsoft\Windows NT\CurrentVersion");

            return key?.GetValue("ProductName")?.ToString() ?? "Unknown";
        }
    }
}
