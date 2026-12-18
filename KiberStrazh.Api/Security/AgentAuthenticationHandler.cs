using KiberStrazh.Core.Contracts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace KiberStrazh.Api.Security
{
    public class AgentAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        private readonly IAgentAuthenticationService authenticationService;

        public AgentAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options, 
            ILoggerFactory logger, 
            UrlEncoder encoder,
            IAgentAuthenticationService _authenticationService) 
            : base(options, logger, encoder)
        {
            authenticationService = _authenticationService;
        }

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            string authorization = Request.Headers.Authorization.ToString();

            if (!AuthenticationHeaderValue.TryParse(authorization, out var header) ||
                            header.Scheme != "Bearer" ||
                            string.IsNullOrWhiteSpace(header.Parameter))
            {
                return AuthenticateResult.NoResult();
            }

            string? agentId = await authenticationService.AuthenticateAsync(header.Parameter);

            if (agentId == null)
            {
                return AuthenticateResult.Fail("Invalid Agent token");
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, agentId),
                new Claim(ClaimTypes.Role, "Agent")
            };

            var identity = new ClaimsIdentity(claims, Scheme.Name);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, Scheme.Name);

            return AuthenticateResult.Success(ticket);
        }
    }
}
