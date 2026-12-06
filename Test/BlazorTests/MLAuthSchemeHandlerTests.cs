using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Web;
using Xunit;

public class MLAuthSchemeHandlerTests
{
 [Theory]
 [InlineData("valid-token", true)]
 [InlineData("invalid-token", false)]
 public async Task AuthenticateChecksToken(string token, bool expectedSuccess)
 {
  string validatedToken = null;
  using var services = CreateServices(options => options.ValidateToken = value =>
  {
   validatedToken = value;
   return value == "valid-token";
  });
  using var scope = services.CreateScope();
  var context = CreateContext(scope.ServiceProvider, token);

  var result = await context.AuthenticateAsync("ML");

  Assert.Equal(token, validatedToken);
  Assert.Equal(expectedSuccess, result.Succeeded);
  if (expectedSuccess)
  {
   Assert.Equal(token, result.Principal.FindFirst(ClaimTypes.Name).Value);
   Assert.Equal("ML", result.Ticket.AuthenticationScheme);
  }
  else
  {
   Assert.Equal("Invalid token", result.Failure.Message);
  }
 }

 [Fact]
 public async Task MissingTokenIsRejectedWithoutCallingValidator()
 {
  bool called = false;
  using var services = CreateServices(options => options.ValidateToken = _ => { called = true; return true; });
  using var scope = services.CreateScope();
  var context = CreateContext(scope.ServiceProvider, null);

  var result = await context.AuthenticateAsync("ML");

  Assert.False(result.Succeeded);
  Assert.False(called);
  Assert.Equal("No Access", result.Failure.Message);
 }

 [Fact]
 public async Task MissingValidatorRejectsToken()
 {
  using var services = CreateServices(_ => { });
  using var scope = services.CreateScope();
  var context = CreateContext(scope.ServiceProvider, "valid-token");

  var result = await context.AuthenticateAsync("ML");

  Assert.False(result.Succeeded);
  Assert.Equal("Token validation is not configured", result.Failure.Message);
 }

 [Fact]
 public async Task ValidatorFailureIsNotTreatedAsValid()
 {
  using var services = CreateServices(options => options.ValidateToken = _ => throw new InvalidOperationException("Backend unavailable"));
  using var scope = services.CreateScope();
  var context = CreateContext(scope.ServiceProvider, "valid-token");

  var error = await Assert.ThrowsAsync<InvalidOperationException>(() => context.AuthenticateAsync("ML"));

  Assert.Equal("Backend unavailable", error.Message);
 }

 private static ServiceProvider CreateServices(Action<MLAuthSchemeOptions> configure)
 {
  var services = new ServiceCollection();
  services.AddLogging();
  services.AddHttpContextAccessor();
  services.AddAuthentication().AddScheme<MLAuthSchemeOptions, MLAuthSchemeHandler>("ML", configure);
  return services.BuildServiceProvider();
 }

 private static DefaultHttpContext CreateContext(IServiceProvider services, string token)
 {
  var context = new DefaultHttpContext { RequestServices = services };
  if (token != null) context.Request.Headers.Cookie = "MLToken=" + token;
  services.GetRequiredService<IHttpContextAccessor>().HttpContext = context;
  return context;
 }
}
