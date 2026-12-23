using KiberStrazh.Agent.Collectors;
using KiberStrazh.Agent.Configuration;
using KiberStrazh.Agent.Providers;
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

            builder.Services.AddHttpClient<AgentPairingService>(client =>
            {
                client.BaseAddress = new Uri(builder.Configuration["Agent:ApiBaseUrl"]);
            });

            builder.Services.AddSingleton<ISystemInfoProvider, WindowsSystemInfoProvider>();
            builder.Services.AddSingleton<IResourceProvider, WindowsResourceInfoProvider>();
            builder.Services.AddSingleton<IProcessProvider, WindowsProcessProvider>();
            builder.Services.AddSingleton<INetworkProvider, WindowsNetworkProvider>();

            builder.Services.AddSingleton<SystemInfoCollector>();
            builder.Services.AddSingleton<ResourceCollector>();
            builder.Services.AddSingleton<ProcessCollector>();
            builder.Services.AddSingleton<NetworkCollector>();
            builder.Services.AddSingleton<AgentTokenStore>();
            builder.Services.AddSingleton<AgentPairingStore>();

            builder.Services.AddHostedService<AgentWorker>();

            builder.Services.AddHttpClient<AgentApiClient>(client =>
            {
                client.BaseAddress = new Uri(builder.Configuration["Agent:ApiBaseUrl"]!);
            });

            var host = builder.Build();
            host.Run();
        }
    }
}