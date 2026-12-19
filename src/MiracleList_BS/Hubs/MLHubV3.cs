using System;
using System.Threading.Tasks;
using ITVisions;
using Microsoft.AspNetCore.SignalR;

namespace MiracleList_Backend.Hubs
{

 /// <summary>
 /// Die Blazor Server-Implementierung der MiracleList-Webanwendung besitzt
 /// einen eigenen SignalR-Hub, denn das MiracleList-Backend mit dem dortigen Hub
 /// wird hier nicht verwendet.
 /// </summary>
 public class MLHubV3 : Hub<IMLHubV3>
 {
  /// <summary>
  /// Die token ist eigentliche eine Zahl. Zur Kompatibilität mit dem 3-Tier-Ansatz, wo ein Token (Text) verwendet wird, wird hier auch die token per Text übermittelt
  /// </summary>
  /// <param name="token"></param>
  private void Checktoken(string token)
  {
   Guid tokenGuid = Guid.Empty;
   if (!Guid.TryParse(token, out tokenGuid)) throw new ApplicationException("Wrong token format");
   var u = new BL.UserManager(tokenGuid.ToString()).CurrentUser;
   if (u == null) throw new ApplicationException("Unknown user ID");
  }

  //[HubMethodName("Register")] -> nur, wenn Name der Nachricht anders als Methodennamen sein soll
  public async Task Register(string token)
  {
   Checktoken(token);

   // Alle Clients (== Browser) eines Benutzers bilden eine Gruppe (anhand des Token)
   await base.Groups.AddToGroupAsync(Context.ConnectionId, token);
  }

  public async Task CategoryListUpdate(string token)
  {
   Checktoken(token);

   // Protokollierung
   new BL.LogManager().Log(BO.Event.Call, BO.Severity.Information, "User=" + token, nameof(CategoryListUpdate));
   // Sende Benachrichtigung an die ganze Gruppe, außer der aktuellen Verbindung!
   await Clients.OthersInGroup(token).CategoryListUpdate(Context.ConnectionId);
  }

  public async Task TaskListUpdate(string token, BO.Category category)
  {
   if (category == null) return;
   Checktoken(token);

   // Protokollierung
   new BL.LogManager().Log(BO.Event.Call, BO.Severity.Information, "User=" + token + "Category=" + category.CategoryID, nameof(TaskListUpdate));
   // Sende Benachrichtigung an die ganze Gruppe, außer der aktuellen Verbindung!
   await Clients.OthersInGroup(token).TaskListUpdate(Context.ConnectionId, category);
  }

  /// <summary>
  /// Beim Aufbau einer Verbindung eines Clients zu diesem Hub
  /// </summary>
  public override async Task OnConnectedAsync()
  {
   var logMessage = "";
   logMessage = logMessage.AddLine(DateTime.Now.ToString() + " OnConnectedAsync: " + Context.ConnectionId.ToString() + "/" + Context.UserIdentifier);
   //foreach (var f in Context.Features)
   //{
   // logMessage = logMessage.AddLine(f.Key + ": " + f.Value);
   //}
   WriteToLog(logMessage);
   await base.OnConnectedAsync();
  }

  /// <summary>
  /// Beim Beenden einer Verbindung eines Clients zu diesem Hub
  /// </summary>
  public override async Task OnDisconnectedAsync(Exception exception)
  {
   var logMessage = "";
   logMessage = logMessage.AddLine(DateTime.Now.ToString() + " OnDisconnectedAsync: " + Context.ConnectionId.ToString() + "/" + Context.UserIdentifier);
   WriteToLog(logMessage);
   await base.OnDisconnectedAsync(exception);
  }

  private static void WriteToLog(string logMessage)
  {
   //using (StreamWriter w = File.AppendText(@"t:\log.txt"))
   //{
   // w.WriteLine(logMessage + "\n");
   //}
  }

 }
}
