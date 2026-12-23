using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KiberStrazh.Core.Contracts
{
    public interface ITokenProtectionService
    {
        string Protect(string token);

        string Unprotect(string protectedToken);
    }
}
