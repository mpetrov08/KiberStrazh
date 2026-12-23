using KiberStrazh.Agent.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace KiberStrazh.Agent.Services
{
    public class AgentPairingStore
    {
        private readonly string pairingFilePath;

        public AgentPairingStore()
        {
            string directory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "KiberStrazh");

            Directory.CreateDirectory(directory);

            pairingFilePath = Path.Combine(directory, "agent-pairing.dat");
        }

        public void SavePairing(PendingPairingData pairingData)
        {
            string json = JsonSerializer.Serialize(pairingData);

            byte[] data = Encoding.UTF8.GetBytes(json);

            byte[] protectedData = ProtectedData.Protect(
                data,
                null,
                DataProtectionScope.CurrentUser);

            File.WriteAllBytes(pairingFilePath, protectedData);
        }

        public PendingPairingData? GetPairing()
        {
            if (!File.Exists(pairingFilePath))
            {
                return null;
            }

            byte[] protectedData = File.ReadAllBytes(pairingFilePath);

            byte[] data = ProtectedData.Unprotect(
                protectedData,
                null,
                DataProtectionScope.CurrentUser);

            string json = Encoding.UTF8.GetString(data);

            return JsonSerializer.Deserialize<PendingPairingData>(json); 
        }

        public void DeletePairing()
        {
            if (File.Exists(pairingFilePath))
            {
                File.Delete(pairingFilePath);
            }
        }
    }
}
