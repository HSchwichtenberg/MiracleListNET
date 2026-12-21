using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Web;
using Xunit;

public class MLAuthSchemeHandlerTests
{
 [Theory]
 [InlineData(null)]
 [InlineData("valid-token")]
 [InlineData("invalid-token")]
 public async Task AuthenticateRejectsRequestsDuringStaticSsr(string token)
 {
  var services = new ServiceCollection();
  services.AddLogging();
  services.AddHttpContextAccessor();
  services.AddAuthentication().AddScheme<MLAuthSchemeOptions, MLAuthSchemeHandler>("ML", _ => { });
  using var provider = services.BuildServiceProvider();
  using var scope = provider.CreateScope();
  var context = new DefaultHttpContext { RequestServices = scope.ServiceProvider };
  if (token != null) context.Request.Headers.Cookie = "MLToken=" + token;
  scope.ServiceProvider.GetRequiredService<IHttpContextAccessor>().HttpContext = context;

  var result = await context.AuthenticateAsync("ML");

  Assert.False(result.Succeeded);
  Assert.Equal("Authentifizierung nur in Blazor Server", result.Failure.Message);
 }
}
