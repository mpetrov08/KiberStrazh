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
        private readonly AgentPairingStore agentPairingStore;

        public AgentPairingService(HttpClient _httpClient, 
            AgentTokenStore _agentTokenStore, 
            ILogger<AgentPairingService> _logger,
            AgentPairingStore _agentPairingStore)
        {
            httpClient = _httpClient;
            agentTokenStore = _agentTokenStore;
            logger = _logger;
            agentPairingStore = _agentPairingStore;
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

            agentPairingStore.SavePairing(new PendingPairingData
            {
                RequestId = result.RequestId,
                Code = result.Code
            });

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
            agentPairingStore.DeletePairing();

            logger.LogInformation("Agent token received and stored successfully");

            return true;
        }

        public async Task<bool> EnsurePairedAsync(CancellationToken cancellationToken = default)
        {
            string? token = agentTokenStore.GetToken();

            if (!string.IsNullOrWhiteSpace(token))
            {
                return true;
            }

            var pairingData = agentPairingStore.GetPairing();

            if (pairingData == null)
            {
                var pairingRequest = await CreatePairingRequestAsync(cancellationToken);

                pairingData = new PendingPairingData
                {
                    RequestId = pairingRequest.RequestId,
                    Code = pairingRequest.Code
                };
            }

            var result = new PairingRequestResponse
            {
                RequestId = pairingData.RequestId,
                Code = pairingData.Code
            };

            return await RetrieveAgentTokenAsync(result, cancellationToken);
        }
    }
}
