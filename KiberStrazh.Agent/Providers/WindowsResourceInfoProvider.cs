using KiberStrazh.Agent.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace KiberStrazh.Agent.Providers
{
    public class WindowsResourceInfoProvider : IResourceProvider, IDisposable
    {
        private readonly PerformanceCounter cpuCounter;

        public WindowsResourceInfoProvider()
        {
            cpuCounter = new PerformanceCounter(
                "Processor",
                "% Processor Time",
                "_Total");

            cpuCounter.NextValue();
        }

        public ResourceInfo Collect()
        {
            var memory = new MemoryStatusEx
            {
                dwLength = (uint)Marshal.SizeOf<MemoryStatusEx>()
            };

            if (!GlobalMemoryStatusEx(ref memory))
                throw new InvalidOperationException("Cannot read RAM information.");

            var drive = new DriveInfo(
                Path.GetPathRoot(Environment.SystemDirectory));

            long totalRam = (long)memory.ullTotalPhys;
            long availableRam = (long)memory.ullAvailPhys;

            return new ResourceInfo
            {
                TotalRam = totalRam,
                AvailableRam = availableRam,
                UsedRam = totalRam - availableRam,
                TotalDiskSpace = drive.TotalSize,
                AvailableDiskSpace = drive.AvailableFreeSpace,
                CpuUsagePercentage = cpuCounter.NextValue(),
                LogicalProcessorCount = Environment.ProcessorCount
            };
        }

        public void Dispose()
        {
            cpuCounter.Dispose();
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GlobalMemoryStatusEx(ref MemoryStatusEx memory);

        [StructLayout(LayoutKind.Sequential)]
        private struct MemoryStatusEx
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
        }
    }
}
