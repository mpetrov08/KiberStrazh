using KiberStrazh.Agent.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace KiberStrazh.Agent.Services
{
    public class AgentApiClient
    {
        private readonly HttpClient httpClient;

        public AgentApiClient(HttpClient _httpClient)
        {
            httpClient = _httpClient;
        }

        public async Task SendTelemetryAsync(AgentTelemetry telemetry, string token, CancellationToken cancellationToken = default)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, "api/telemetry");

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            request.Content = JsonContent.Create(telemetry);

            using var response = await httpClient.SendAsync(request, cancellationToken);

            response.EnsureSuccessStatusCode();
        }
    }
}
