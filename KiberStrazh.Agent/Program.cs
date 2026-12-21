using KiberStrazh.Agent.Collectors;
using KiberStrazh.Agent.Configuration;
using KiberStrazh.Agent.Services;

namespace KiberStrazh.Agent
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = Host.CreateApplicationBuilder(args);

            builder.Services.Configure<AgentOptions>(
                builder.Configuration.GetSection(AgentOptions.SectionName));

            builder.Services.AddWindowsService(options =>
            {
                options.ServiceName = "KiberStrazh Agent";
            });

            builder.Services.AddSingleton<SystemInfoCollector>();
            builder.Services.AddHostedService<AgentWorker>();

            var host = builder.Build();
            host.Run();
        }
    }
}