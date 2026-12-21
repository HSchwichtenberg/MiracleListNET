using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebView;
using Microsoft.AspNetCore.Components.WebView.WindowsForms;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MiracleList;
using MiracleList_BD;

namespace MiracleList_BD_WinForms.Desktop;

/// <summary>
/// Hauptfenster der Windows-Forms-Rahmenanwendung: bettet die MiracleList-Blazor-Anwendung ein
/// </summary>
public partial class MainForm : Form
{
 private IConfiguration Configuration { get; set; }
 private ServiceProvider ServiceProvider { get; set; }
 private HybridSharedState HybridSharedState { get; set; }
 private IAppState AppState { get; set; }

 private readonly Timer timer;

 public MainForm()
 {
  InitializeComponent();

  // Icon der Anwendung (aus ApplicationIcon) auch für das Fenster
  try
  {
   this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
  }
  catch (Exception)
  {
   // Standard-Icon behalten
  }

  var services = new ServiceCollection();

  // Einrichten der Blazor-Anwendung
  services.AddWindowsFormsBlazorWebView();

#if DEBUG
  // Nutzung der Browser Developer Tools, nur beim Debugging
  services.AddBlazorWebViewDeveloperTools();
#endif

  // Konfigurationsdatei einlesen und Dienste registrieren (gemeinsam mit WPF-Rahmenanwendung)
  Configuration = BlazorDesktopUtil.BuildConfiguration(Assembly.GetExecutingAssembly());
  BlazorDesktopUtil.AddMiracleListServices(services, Configuration);

  ServiceProvider = services.BuildServiceProvider();

  // Aktualisierung der Statusbar bei Zustandsänderungen in der Blazor-Anwendung
  HybridSharedState = ServiceProvider.GetService<HybridSharedState>();
  AppState = ServiceProvider.GetService<IAppState>();
  HybridSharedState.HybridSharedStateChanged += (o, e) => this.StatusBarUpdate();

  HybridSharedState.HostControl = C_WebView; // Erlaubt der Blazor-App, sein Host-Control zu sehen :-)

  // Events des BlazorWebView Controls
  C_WebView.BlazorWebViewInitializing += (object o, BlazorWebViewInitializingEventArgs e) =>
  {
   e.EnvironmentOptions = new Microsoft.Web.WebView2.Core.CoreWebView2EnvironmentOptions();
  };

  C_WebView.BlazorWebViewInitialized += (object o, BlazorWebViewInitializedEventArgs e) =>
  {
   HybridSharedState.WebView = e.WebView;

   e.WebView.ZoomFactor = 1;
   // Zoomen nicht erlauben
   e.WebView.ZoomFactorChanged += (o, e2) =>
   {
    e.WebView.ZoomFactor = 1;
    MessageBox.Show("Zoomen ist hier nicht erlaubt!");
   };
  };

  // Einbetten der Blazor-Anwendung (Services und HostPage vor den RootComponents setzen)
  C_WebView.Services = ServiceProvider;
  C_WebView.HostPage = System.IO.Path.Combine(AppContext.BaseDirectory, "wwwroot", "index.html");
  C_WebView.RootComponents.Add<MiracleList_BD.Web.App>("#app");
  // Notwendig für die Möglichkeit, den Kopfbereich zu beeinflussen
  C_WebView.RootComponents.Add<HeadOutlet>("head::after");

  // Zeitgesteuerte Aktualisierung der Statusbar
  timer = new Timer();
  timer.Tick += (s, e) => StatusBarUpdate();
  timer.Interval = 1000;
  timer.Start();

  // Statusbar erstmalig befüllen
  StatusBarUpdate();
 }

 private void C_About_Click(object sender, EventArgs e)
 {
  MessageBox.Show(
   this,
   new ITVisions.EnvInfo().GetString(),
   "Windows-Forms-Rahmenanwendung für MiracleList Blazor Desktop");
 }

 /// <summary>
 /// Anzeige in der Statuszeile aktualisieren
 /// </summary>
 public void StatusBarUpdate()
 {
  this.C_Status.Text = BlazorDesktopUtil.GetStatusText(typeof(BlazorWebView), AppState, HybridSharedState);
  this.C_ToolTip.SetToolTip(this.C_Status, "Letzte Aktualisierung in Managed Thread #" + System.Threading.Thread.CurrentThread.ManagedThreadId);
 }
}
