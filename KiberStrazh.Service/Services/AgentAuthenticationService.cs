using KiberStrazh.Core.Contracts;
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
    public class AgentAuthenticationService : IAgentAuthenticationService
    {
        private readonly IRepository repository;

        public AgentAuthenticationService(IRepository _repository)
        {
            repository = _repository;
        }

        public async Task<string?> AuthenticateAsync(string token)
        {
            string tokenHash = Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(token)));

            return await repository
                .AllReadOnly<DeviceAgent>()
                .Where(da => da.TokenHash == tokenHash && da.IsActive && da.RevokedAt == null)
                .Select(da => da.Id)
                .FirstOrDefaultAsync();
        }
    }
}
