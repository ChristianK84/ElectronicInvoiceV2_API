using ElectronicInvoiceV2_API.Helpers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

namespace ElectronicInvoiceV2_API.Middleware
{
    public class TokenAuthenticationMiddleware : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public TokenAuthenticationMiddleware(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            ISystemClock clock)
            : base(options, logger, encoder, clock)
        {
        }

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var path = Request.Path.Value;

            // Ignorar autenticación para login y endpoints públicos
            if (path.Equals("/api/Usuario/LoginAD", System.StringComparison.OrdinalIgnoreCase))
            {
                // No establece identidad, permite acceso anónimo
                return AuthenticateResult.NoResult();
            }

            string authHeader = Request.Headers["Authorization"];

            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
            {
                return AuthenticateResult.Fail("No se encontró token de autenticación");
            }

            string token = authHeader.Substring("Bearer ".Length).Trim();

            if (!UserHelper.IsAuthorizedToken(token, out string username))
            {
                return AuthenticateResult.Fail("Token inválido");
            }

            // Crear claims e identidad
            var claims = new[] { new Claim(ClaimTypes.Name, username) };
            var identity = new ClaimsIdentity(claims, Scheme.Name);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, Scheme.Name);

            return AuthenticateResult.Success(ticket);
        }
    }
}