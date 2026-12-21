using KiberStrazh.Agent.Models;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace KiberStrazh.Agent.Providers
{
    public class WindowsSystemInfoProvider : ISystemInfoProvider
    {
        public SystemInfo Collect()
        {
            using var key = Registry.LocalMachine.OpenSubKey(
                @"SOFTWARE\Microsoft\Windows NT\CurrentVersion");

            return new SystemInfo
            {
                MachineName = Environment.MachineName,
                OperatingSystem = key?.GetValue("ProductName")?.ToString() ?? "Windows",
                OsVersion = Environment.OSVersion.Version.ToString(),
                Architecture = RuntimeInformation.OSArchitecture.ToString()
            };
        }
    }
}
