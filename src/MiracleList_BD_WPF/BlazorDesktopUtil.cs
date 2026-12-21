using System;
using System.Diagnostics;
using System.Reflection;
using BL;
using Blazored.LocalStorage;
using Blazored.Toast;
using ITVisions.Blazor;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Web.WebView2.Core;
using MiracleList;
using MLBlazorRCL.MainView;
using Samples.Komponenteneinbettung.VergleichdatenübergabeZwischenKomponenten;
using Web;

namespace MiracleList_BD;

/// <summary>
/// Gemeinsamer Startcode für die Blazor-Desktop-Rahmenanwendungen (WPF und Windows Forms)
/// </summary>
public static class BlazorDesktopUtil
{
 public const string WebView2DownloadURL = "https://developer.microsoft.com/de-de/microsoft-edge/webview2/";

 public const string WebView2MissingMessage = "❌ Blazor Desktop erfordert Komponente 'Microsoft Edge WebView2'. Diese wurde auf dem System nicht gefunden!\n\nDie Installation des Edge-Browsers selbst reicht nicht!\n\nSiehe " + WebView2DownloadURL + "\n\nMöchten Sie die Komponente jetzt herunterladen?";

 /// <summary>
 /// Liest appsettings.json aus dem Programmverzeichnis und die User Secrets der Anwendung ein.
 /// </summary>
 /// <param name="appAssembly">Assembly der Rahmenanwendung (enthält die UserSecretsId)</param>
 /// <returns>Konfiguration der Anwendung</returns>
 public static IConfiguration BuildConfiguration(Assembly appAssembly)
 {
  var builder = new ConfigurationBuilder()
   .SetBasePath(AppContext.BaseDirectory)
   .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
   .AddUserSecrets(appAssembly, true);
  return builder.Build();
 }

 /// <summary>
 /// Registriert alle Dienste der MiracleList-Blazor-Anwendung, die unabhängig von der Rahmenanwendung sind.
 /// Die Registrierung des BlazorWebView (AddWpfBlazorWebView/AddWindowsFormsBlazorWebView) erfolgt in der Rahmenanwendung.
 /// </summary>
 /// <param name="services">Dienstsammlung</param>
 /// <param name="configuration">Konfiguration der Anwendung</param>
 public static void AddMiracleListServices(IServiceCollection services, IConfiguration configuration)
 {
  services.AddSingleton<IConfiguration>(configuration);

  #region Services für Shared Objects zwischen Desktop und Web
  services.AddSingleton<HybridSharedState>();
  #endregion

  #region Services für MiracleList-Web
  services.AddBlazorUtil();
  services.AddScoped<IMLAuthenticationStateProvider, MLAuthenticationStateProvider2Tier>();
  services.AddScoped<AuthenticationStateProvider, MLAuthenticationStateProvider2Tier>();
  services.AddAuthorizationCore();
  services.AddBlazoredLocalStorage();
  services.AddBlazorContextMenu();
  services.AddBlazoredToast();
  services.AddSingleton<IAppState, AppState>();
  services.AddScoped<IMiracleListProxy, MiracleListNoProxy>();

  // Die folgenden beiden DI-Statements sind nur notwendig, weil gemeinsame (!) Razor-Komponenten den PersistentComponentState nutzen,
  // der in Blazor-Hybrid normalerweise gar nicht gebraucht wird
  services.AddSingleton<ComponentStatePersistenceManager>();
  services.AddSingleton<PersistentComponentState>(sp => sp.GetRequiredService<ComponentStatePersistenceManager>().State);
  #endregion

  #region DI für Beispiele außerhalb der MiracleList
  // Für Session-State-Demo
  services.AddScoped<TypedSessionState>();
  services.AddScoped<GenericSessionState>();
  services.AddScoped<CounterState>();

  // für HttpClient
  services.AddScoped<System.Net.Http.HttpClient>();

  // für Mehrspachigkeit
  services.AddLocalization();
  #endregion

  #region Zusätzliche Komponenten, die MLBlazorRCL rendern soll
  // Datei-UploadChangeEventArgs bei TaskEdit.razor
  AdditionalComponents.TaskEditAdditionalComponent = typeof(MLBlazorRCL.Files.FilesFromFilesystem);
  // Export-Schaltflächen
  AdditionalComponents.TaskExportAdditionalComponent = typeof(Web.Components.Export);
  #endregion
 }

 /// <summary>
 /// Liefert den Text für die Statusleiste der Rahmenanwendung.
 /// </summary>
 /// <param name="blazorWebViewType">Typ des verwendeten BlazorWebView-Steuerelements (WPF oder Windows Forms)</param>
 /// <param name="appState">Zustand der MiracleList-Anwendung</param>
 /// <param name="hybridSharedState">Gemeinsamer Zustand zwischen Rahmenanwendung und Blazor</param>
 /// <returns>Statustext</returns>
 public static string GetStatusText(Type blazorWebViewType, IAppState appState, HybridSharedState hybridSharedState)
 {
  string blazorDesktopAssemblyFileVersion = "n/a";
  try
  {
   // Das kann fehlschlagen bei Single-File-Deployment
   blazorDesktopAssemblyFileVersion = FileVersionInfo.GetVersionInfo(blazorWebViewType.Assembly.Location).FileVersion;
  }
  catch (Exception)
  {
  }

  string webViewVersion = "n/a";
  try
  {
   webViewVersion = CoreWebView2Environment.GetAvailableBrowserVersionString();
  }
  catch (Exception)
  {
  }

  return $"{System.Runtime.InteropServices.RuntimeInformation.OSDescription} | {System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription} | Blazor Desktop {blazorDesktopAssemblyFileVersion} | " +
   "WebView " + webViewVersion + " | " +
   $"Process #{Environment.ProcessId} | {System.IO.Path.GetFileName(Environment.ProcessPath)} | {Process.GetCurrentProcess().WorkingSet64 / 1024 / 1024} MB | {DateTime.Now.ToLongTimeString()} | {(appState.IsLoggedIn ? appState.Username : "Kein Benutzer")} | {hybridSharedState.Location ?? "Starting..."}";
 }
}
