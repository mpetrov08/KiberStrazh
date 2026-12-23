using KiberStrazh.Agent.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace KiberStrazh.Agent.Services
{
    public class AgentPairingService
    {
        private readonly HttpClient httpClient;
        private readonly AgentTokenStore agentTokenStore;
        private readonly ILogger<AgentPairingService> logger;

        public AgentPairingService(HttpClient _httpClient, 
            AgentTokenStore _agentTokenStore, 
            ILogger<AgentPairingService> _logger)
        {
            httpClient = _httpClient;
            agentTokenStore = _agentTokenStore;
            logger = _logger;
        }

        public async Task<PairingRequestResponse> CreatePairingRequestAsync(CancellationToken cancellationToken = default)
        {
            var request = new CreatePairingRequest
            {
                MachineName = Environment.MachineName
            };

            using var response = await httpClient.PostAsJsonAsync(
                "api/PairingRequests",
                request,
                cancellationToken);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<PairingRequestResponse>(cancellationToken: cancellationToken);

            if (result == null || 
                string.IsNullOrWhiteSpace(result.RequestId) ||
                string.IsNullOrWhiteSpace(result.Code))
            {
                throw new InvalidOperationException("The API returned an invalid pairing response.");
            }

            logger.LogInformation("Pairing request created successfully. Request ID: {RequestID}", result.RequestId);

            return result;
        }

        public async Task<bool> RetrieveAgentTokenAsync(PairingRequestResponse pairingRequest, CancellationToken cancellationToken = default)
        {
            var request = new RetrieveAgentTokenRequest
            {
                Code = pairingRequest.Code
            };

            using var response = await httpClient.PostAsJsonAsync(
                $"api/PairingRequests/{pairingRequest.RequestId}/token",
                request,
                cancellationToken);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                logger.LogInformation(
                    "Pairing request {RequestId} is not approved yet.",
                    pairingRequest.RequestId);

                return false;
            }

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<RetrieveAgentTokenResponse>(cancellationToken: cancellationToken);


            if (result == null || string.IsNullOrWhiteSpace(result.Token))
            {
                throw new InvalidOperationException("The API returned an invalid agent token.");
            }

            agentTokenStore.SaveToken(result.Token);

            logger.LogInformation("Agent token received and stored successfully");

            return true;
        }
    }
}
