using KiberStrazh.Core.Contracts;
using KiberStrazh.Infrastructure.Data.Models;
using KiberStrazh.Infrastructure.Repository;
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

        public PairingRequestService(IRepository _repository)
        {
            repository = _repository;
        }

        public async Task<string> CreatePairingRequestAsync(string machineName)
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

            return code;
        }

        private static string HashCode(string code)
        {
            byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(code));
            return Convert.ToHexString(hash);
        }
    }
}
