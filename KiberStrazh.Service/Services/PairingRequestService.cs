using KiberStrazh.Core.Contracts;
using KiberStrazh.Core.DTOs;
using KiberStrazh.Infrastructure.Data.Models;
using KiberStrazh.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace KiberStrazh.Core.Services
{
    public class PairingRequestService : IPairingRequestService
    {
        private readonly IRepository repository;
        private readonly ITokenProtectionService tokenProtectionService;

        public PairingRequestService(IRepository _repository, ITokenProtectionService _tokenProtectionService)
        {
            repository = _repository;
            tokenProtectionService = _tokenProtectionService;
        }

        public async Task<CreatePairingRequestResponseDto> CreatePairingRequestAsync(string machineName)
        {
            string code = Guid.NewGuid().ToString("N");

            var pairingRequest = new PairingRequest
            {
                MachineName = machineName,
                CodeHash = HashCode(code),
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(1)
            };

            await repository.AddAsync(pairingRequest);
            await repository.SaveChangesAsync();

            return new CreatePairingRequestResponseDto
            {
                RequestId = pairingRequest.Id,
                Code = code
            };
        }

        public async Task<List<PairingRequestDto>> GetPendingRequestsAsync()
        {
            var pendingRequests = await repository.AllReadOnly<PairingRequest>()
                .Where(pr => pr.UsedAt == null && pr.ExpiresAt > DateTime.UtcNow && pr.RejectedAt == null)
                .Select(pr => new PairingRequestDto
                {
                    Id = pr.Id,
                    MachineName = pr.MachineName,
                    CreatedAt = pr.CreatedAt,
                    ExpiresAt = pr.ExpiresAt,
                })
                .ToListAsync();

            return pendingRequests;
        }

        public async Task<bool> IsPairingCodeValidAsync(string code)
        {
            string codeHash = HashCode(code);

            var request = await repository
                .AllReadOnly<PairingRequest>()
                .FirstOrDefaultAsync(pr => pr.CodeHash == codeHash && pr.RejectedAt == null);

            return request != null && request.UsedAt == null && request.ExpiresAt > DateTime.UtcNow;
        }

        private static string HashCode(string code)
        {
            byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(code));
            return Convert.ToHexString(hash);
        }

        public async Task<bool> ApprovePairingRequestAsync(string requestId, string deviceId)
        {
            var request = await repository
                .All<PairingRequest>()
                .FirstOrDefaultAsync(pr => pr.Id == requestId);

            if (request == null || request.UsedAt != null || request.ExpiresAt <= DateTime.UtcNow || request.RejectedAt != null)
            {
                return false;
            }

            var device = await repository
                .All<Device>()
                .FirstOrDefaultAsync(d => d.Id == deviceId && !d.IsDeleted);

            if (device == null)
            {
                return false;
            }

            bool hasActiveAgent = await repository.AllReadOnly<DeviceAgent>()
                .AnyAsync(da => da.DeviceId == deviceId && da.IsActive && da.RevokedAt == null);

            if (hasActiveAgent)
            {
                return false;
            }

            request.DeviceId = deviceId;
            request.UsedAt = DateTime.UtcNow;

            string token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

            request.ProtectedToken = tokenProtectionService.Protect(token);

            var deviceAgent = new DeviceAgent()
            {
                DeviceId = deviceId,
                InstalledAt = DateTime.UtcNow,
                IsActive = true,
                TokenHash = HashCode(token)
            };

            await repository.AddAsync(deviceAgent);
            await repository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> RejectPairingRequestAsync(string requestId)
        {
            var request = await repository
                .All<PairingRequest>()
                .FirstOrDefaultAsync(pr => pr.Id == requestId);

            if (request == null || request.UsedAt != null || request.RejectedAt != null || request.ExpiresAt <= DateTime.UtcNow)
            {
                return false;
            }

            request.RejectedAt = DateTime.UtcNow;
            await repository.SaveChangesAsync();

            return true;
        }

        public async Task<string?> RetrieveAgentTokenAsync(string requestId, string code)
        {
            string codeHash = HashCode(code);

            var request = await repository
                .All<PairingRequest>()
                .FirstOrDefaultAsync(pr => pr.Id == requestId);

            if (request == null || 
                request.CodeHash != codeHash || 
                request.UsedAt == null || 
                request.RejectedAt != null ||
                request.ExpiresAt <= DateTime.UtcNow ||
                request.TokenDeliveredAt != null ||
                request.ProtectedToken == null)
            {
                return null;
            }

            string token = tokenProtectionService.Unprotect(request.ProtectedToken);

            request.ProtectedToken = null;
            request.TokenDeliveredAt = DateTime.UtcNow;

            try
            {
                await repository.SaveChangesAsync();
                return token;
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }
    }
}
