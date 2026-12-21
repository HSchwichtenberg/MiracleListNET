using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;
using MiracleList_BD;
using MiracleList_BD_WinForms.Desktop;

namespace MiracleList_BD_WinForms;

/// <summary>
/// Einstiegspunkt der Windows-Forms-Rahmenanwendung für MiracleList Blazor Desktop
/// </summary>
internal static class Program
{
 /// <summary>
 /// Startet die Anwendung
 /// </summary>
 [STAThread]
 private static void Main()
 {
  // Muss vor dem Erzeugen des ersten Fensters erfolgen
  Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
  ApplicationConfiguration.Initialize();

  SetupExceptionHandling();

  if (!WebView2Helper.IsWebView2Installed(out string version))
  {
   var result = MessageBox.Show(BlazorDesktopUtil.WebView2MissingMessage, $"{Process.GetCurrentProcess().ProcessName}: WebView2 not found", MessageBoxButtons.YesNo);
   if (result == DialogResult.Yes)
   {
    Process.Start(new ProcessStartInfo
    {
     FileName = BlazorDesktopUtil.WebView2DownloadURL,
     UseShellExecute = true
    });
   }
   Environment.Exit(1);
  }

  Application.Run(new MainForm());
 }

 /// <summary>
 /// Globale Fehlerbehandlung (analog zur WPF-Rahmenanwendung)
 /// </summary>
 private static void SetupExceptionHandling()
 {
  AppDomain.CurrentDomain.UnhandledException += (s, e) =>
  {
   MessageBox.Show(e.ExceptionObject.ToString(), $"{Process.GetCurrentProcess().ProcessName}: AppDomain.CurrentDomain.UnhandledException");
  };

  Application.ThreadException += (s, e) =>
  {
   MessageBox.Show(e.Exception.ToString(), $"{Process.GetCurrentProcess().ProcessName}: Application.ThreadException");
  };

  TaskScheduler.UnobservedTaskException += (s, e) =>
  {
   MessageBox.Show(e.Exception.ToString(), $"{Process.GetCurrentProcess().ProcessName}: TaskScheduler.UnobservedTaskException");
   e.SetObserved();
  };
 }
}
