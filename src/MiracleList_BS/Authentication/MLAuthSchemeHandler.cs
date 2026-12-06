using System;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MiracleList;
#nullable enable

namespace Web;

/// <summary>
/// Notwendig für Blazor Static SSR. Die Anwendung muss eine Tokenprüfung
/// über MLAuthSchemeOptions.ValidateToken konfigurieren.
/// </summary>
public class MLAuthSchemeHandler : AuthenticationHandler<MLAuthSchemeOptions>
{
 public MLAuthSchemeHandler(
     IOptionsMonitor<MLAuthSchemeOptions> options,
     ILoggerFactory logger,
     UrlEncoder encoder, IHttpContextAccessor httpContextAccessor)
     : base(options, logger, encoder)
 {
  HttpContextAccessor = httpContextAccessor;
 }

 public IMLAuthenticationStateProvider? AuthenticationStateProvider { get; }
 public IHttpContextAccessor HttpContextAccessor { get; }
 const string TokenStorageKey = "MLToken";

 protected async override Task<AuthenticateResult> HandleAuthenticateAsync()
 {
  string token = HttpContextAccessor.HttpContext?.Request.Cookies[TokenStorageKey] ?? "";
  if (string.IsNullOrEmpty(token))
  {
   return AuthenticateResult.Fail("No Access");
  }
  if (Options.ValidateToken == null)
  {
   Logger.LogWarning("No token validator is configured for authentication scheme {Scheme}", Scheme.Name);
   return AuthenticateResult.Fail("Token validation is not configured");
  }
  if (!Options.ValidateToken(token))
  {
   return AuthenticateResult.Fail("Invalid token");
  }

  var claims = new[] { new Claim(ClaimTypes.Name, token) };
  var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "ML"));
  var ticket = new AuthenticationTicket(principal, Scheme.Name);
  return AuthenticateResult.Success(ticket);
 }
}

public class MLAuthSchemeOptions : AuthenticationSchemeOptions
{
 public Func<string, bool>? ValidateToken { get; set; }
}