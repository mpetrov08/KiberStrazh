using Microsoft.AspNetCore.DataProtection;

namespace KiberStrazh.Api.Security
{
    public class TokenProtectionService
    {
        private readonly IDataProtector protector;

        public TokenProtectionService(IDataProtectionProvider provider)
        {
            protector = provider.CreateProtector("KiberStrazh.AgentToken");
        }

        public string Protect(string token)
        {
            return protector.Protect(token);
        }

        public string Unprotect (string protectedToken)
        {
            return protector.Unprotect(protectedToken);
        }
    }
}
