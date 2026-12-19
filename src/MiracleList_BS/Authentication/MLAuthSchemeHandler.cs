using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Web;

/// <summary>
/// Diese Klasse ist nur für Static SSR Prerendering notwendig, um den Benutzer auf die /Login-Seite zu leiten
/// </summary>
public class MLAuthSchemeHandler : AuthenticationHandler<MLAuthSchemeOptions>
{
 public MLAuthSchemeHandler(
     IOptionsMonitor<MLAuthSchemeOptions> options,
     ILoggerFactory logger,
     UrlEncoder encoder, IHttpContextAccessor httpContextAccessor) : base(options, logger, encoder)
 {
 }

 protected async override Task<AuthenticateResult> HandleAuthenticateAsync()
 {
  return AuthenticateResult.Fail("Authentifizierung nur in Blazor Server");
 }
}

public class MLAuthSchemeOptions : AuthenticationSchemeOptions
{
}