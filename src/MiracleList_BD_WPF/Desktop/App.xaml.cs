
using System;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MiracleList_BD;

namespace MiracleList_BD_WPF.Desktop;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class WPFApp : Application
{

 private void Application_Startup(object sender, StartupEventArgs e)
 {

  // Sprache festlegen beim Anwendungstart
  //var culture = new CultureInfo("en-US");
  //CultureInfo.DefaultThreadCurrentCulture = culture;
  //CultureInfo.DefaultThreadCurrentUICulture = culture;
  //Thread.CurrentThread.CurrentCulture = culture;
  //Thread.CurrentThread.CurrentCulture = culture;

  SetupExceptionHandling();

  if (!WebView2Helper.IsWebView2Installed(out string version))
  {
   var result = MessageBox.Show(BlazorDesktopUtil.WebView2MissingMessage, $"{System.Diagnostics.Process.GetCurrentProcess().ProcessName}: WebView2 not found", MessageBoxButton.YesNo);
   if (result == MessageBoxResult.Yes)
   {
    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
    {
     FileName = BlazorDesktopUtil.WebView2DownloadURL,
     UseShellExecute = true
    });
   }
   Environment.Exit(1);
  }

 }

 private void SetupExceptionHandling()
 {
  AppDomain.CurrentDomain.UnhandledException += (s, e) =>
  {
   MessageBox.Show((e.ExceptionObject).ToString(), $"{System.Diagnostics.Process.GetCurrentProcess().ProcessName}: AppDomain.CurrentDomain.UnhandledException");
  };

  DispatcherUnhandledException += (s, e) =>
  {
   {
    MessageBox.Show(e.Exception.ToString(), $"{System.Diagnostics.Process.GetCurrentProcess().ProcessName}: DispatcherUnhandledException");
    e.Handled = true;
   };
  };

  TaskScheduler.UnobservedTaskException += (s, e) =>
  {
   MessageBox.Show(e.Exception.ToString(), $"{System.Diagnostics.Process.GetCurrentProcess().ProcessName}: TaskScheduler.UnobservedTaskException");
   e.SetObserved();
  };
 }
}