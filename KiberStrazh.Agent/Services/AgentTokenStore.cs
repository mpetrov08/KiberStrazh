using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace KiberStrazh.Agent.Services
{
    public class AgentTokenStore
    {
        private readonly string tokenFilePath;

        public AgentTokenStore()
        {
            string directory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "KiberStrazh");

            Directory.CreateDirectory(directory);

            tokenFilePath = Path.Combine(directory, "agent-token.dat");
        }

        public void SaveToken(string token)
        {
            byte[] tokenBytes = Encoding.UTF8.GetBytes(token);

            byte[] protectedBytes = ProtectedData.Protect(
                tokenBytes,
                null,
                DataProtectionScope.CurrentUser);

            File.WriteAllBytes(tokenFilePath, protectedBytes);
        }

        public string? GetToken()
        {
            if (!File.Exists(tokenFilePath))
            {
                return null;
            }

            byte[] protectedBytes = File.ReadAllBytes(tokenFilePath);

            byte[] tokenBytes = ProtectedData.Unprotect(
                protectedBytes,
                null,
                DataProtectionScope.CurrentUser);

            return Encoding.UTF8.GetString(tokenBytes);
        }

        public void DeleteToken()
        {
            if (File.Exists(tokenFilePath))
            {
                File.Delete(tokenFilePath);
            }
        }
    }
}
