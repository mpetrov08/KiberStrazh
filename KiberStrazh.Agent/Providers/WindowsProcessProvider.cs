using KiberStrazh.Agent.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KiberStrazh.Agent.Providers
{
    public class WindowsProcessProvider : IProcessProvider
    {
        public List<ProcessInfo> Collect()
        {
            var processes = new List<ProcessInfo>();

            foreach (var process in Process.GetProcesses())
            {
                try
                {
                    processes.Add(new ProcessInfo
                    {
                        ProcessId = process.Id,
                        ProcessName = process.ProcessName,
                        MemoryUsage = process.WorkingSet64
                    });
                }
                catch (Exception)
                {

                }
                finally
                {
                    process.Dispose();
                }
            }

            return processes;
        }
    }
}
