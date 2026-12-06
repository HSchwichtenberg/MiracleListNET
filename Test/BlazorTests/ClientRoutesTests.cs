using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components.Routing;
using Web.Client;
using Xunit;

public class ClientRoutesTests
{
 [Fact]
 public async Task RepeatedLoadsDoNotDuplicateAssemblies()
 {
  var routes = new Routes();
  var assemblies = GetAssemblies(routes);
  var existing = typeof(Samples.SamplesList).Assembly;
  var added = typeof(ClientRoutesTests).Assembly;
  Func<Task<IEnumerable<Assembly>>> load = () => Task.FromResult<IEnumerable<Assembly>>(new[] { existing, added, added });

  await AddAssembliesAsync(routes, load, CancellationToken.None);
  await AddAssembliesAsync(routes, load, CancellationToken.None);

  Assert.Equal(1, assemblies.Count(assembly => assembly == existing));
  Assert.Equal(1, assemblies.Count(assembly => assembly == added));
  Assert.Equal(assemblies.Count, assemblies.Distinct().Count());
 }

 [Fact]
 public async Task CancelledNavigationDoesNotLoadAssemblies()
 {
  var routes = new Routes();
  using var cancellation = new CancellationTokenSource();
  cancellation.Cancel();

  await Assert.ThrowsAnyAsync<OperationCanceledException>(() => NavigateAsync(routes, CreateNavigationContext("samples", cancellation.Token)));
 }

 [Fact]
 public async Task CancellationDuringLoadDoesNotAddAssemblies()
 {
  var routes = new Routes();
  var assemblies = GetAssemblies(routes);
  var added = typeof(ClientRoutesTests).Assembly;
  var pending = new TaskCompletionSource<IEnumerable<Assembly>>(TaskCreationOptions.RunContinuationsAsynchronously);
  using var cancellation = new CancellationTokenSource();

  var operation = AddAssembliesAsync(routes, () => pending.Task, cancellation.Token);
  cancellation.Cancel();
  await Assert.ThrowsAnyAsync<OperationCanceledException>(() => operation);
  pending.SetResult(new[] { added });

  Assert.DoesNotContain(added, assemblies);
 }

 [Fact]
 public async Task ExistingSamplesAssemblyDoesNotRequireLoadingAgain()
 {
  var routes = new Routes();
  var assemblies = GetAssemblies(routes);
  var before = assemblies.ToArray();

  await NavigateAsync(routes, CreateNavigationContext("samples", CancellationToken.None));
  await NavigateAsync(routes, CreateNavigationContext("samples", CancellationToken.None));

  Assert.Equal(before, assemblies);
 }

 private static NavigationContext CreateNavigationContext(string path, CancellationToken cancellationToken) =>
  (NavigationContext)Activator.CreateInstance(typeof(NavigationContext), BindingFlags.Instance | BindingFlags.NonPublic, null, new object[] { path, cancellationToken }, null);

 private static List<Assembly> GetAssemblies(Routes routes) =>
  (List<Assembly>)typeof(Routes).GetField("additionalAssemblies", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(routes);

 private static Task NavigateAsync(Routes routes, NavigationContext context) =>
  (Task)typeof(Routes).GetMethod("OnNavigateAsync", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(routes, new object[] { context });

 private static Task AddAssembliesAsync(Routes routes, Func<Task<IEnumerable<Assembly>>> load, CancellationToken cancellationToken) =>
  (Task)typeof(Routes).GetMethod("AddAssembliesAsync", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(routes, new object[] { load, cancellationToken });
}
