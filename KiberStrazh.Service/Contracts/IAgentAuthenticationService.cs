using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KiberStrazh.Core.Contracts
{
    public interface IAgentAuthenticationService
    {
        Task<string?> AuthenticateAsync(string token);
    }
}
