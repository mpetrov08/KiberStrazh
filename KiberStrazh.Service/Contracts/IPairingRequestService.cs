using KiberStrazh.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KiberStrazh.Core.Contracts
{
    public interface IPairingRequestService
    {
        Task<string> CreatePairingRequestAsync(string machineName);

        Task<List<PairingRequestDto>> GetPendingRequestsAsync();

        Task<bool> IsPairingCodeValidAsync(string code);

        Task<string?> ApprovePairingRequestAsync(string requestId, string deviceId);

        Task<bool> RejectPairingRequestAsync(string requestId);

        Task<string?> RetrieveAgentTokenAsync(string requestId, string code);
    }
}
