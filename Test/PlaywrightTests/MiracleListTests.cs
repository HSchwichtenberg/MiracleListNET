using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Microsoft.Playwright.MSTest;

namespace PlaywrightTests;

[TestClass]
public class MiracleListTests : PageTest
{
 int anzahlKategorien = 5;
 int anzahlAufgaben = 5;

 string anmeldename = "testuser_" + Guid.NewGuid().ToString("N") + "@test.IT-Visions.de";
 string kennwort = "geheim";
 bool tracingStarted;

 [TestInitialize()]
 public async Task Initialize()
 {
  #region Optional: Tracing starten
  await Context.Tracing.StartAsync(new()
  {
   Screenshots = true,
   Snapshots = true,
   Sources = true,
   Title = TestContext.TestName
  });
  tracingStarted = true;
  #endregion
 }

 [TestCleanup()]
 public async Task Cleanup()
 {
  // Tracing beenden und speichern in ZIP-Datei pro Test
  if (tracingStarted)
   await Context.Tracing.StopAsync(new()
   {
    Path = TestContext.TestName + ".zip"
   });
 }

 [TestMethod]
 public async Task Login()
 {
  #region Optionale TestRunner-Konfiguration per Code
  //await using var browser = await Playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
  //{
  // Headless = true,
  // SlowMo = 1000,
  //});
  //var context = await browser.NewContextAsync();
  #endregion

  #region URL öffnen
  string URL = TestContext?.Properties["URL"]?.ToString() ?? "";
  Console.WriteLine("Öffne: " + URL);
  Assert.IsTrue(URL.IsNotNullOrEmpty());
  await Page.GotoAsync(URL);
  //await Page.PauseAsync(); // Öffnet Inspector und pausiert hier
  #endregion

  // Expect a title "to contain" a substring.
  await Expect(Page).ToHaveTitleAsync(new Regex("MiracleList_B"));
  await Page.ScreenshotAsync(new() { Path = "VorLogin.png" });

  // Login-Formular ausfüllen: Suche über Placeholder
  //await Page.GetByPlaceholder("Ihre E-Mail-Adresse").FillAsync(anmeldename);
  //await Page.GetByPlaceholder("Ihr Kennwort").FillAsync(kennwort);
  //await Page.GetByRole(AriaRole.Button, new() { Name = "Anmelden" }).ClickAsync();
  // oder Suche über ID
  //await Page.FillAsync("#username", anmeldename);
  //await Page.FillAsync("#password", kennwort);
  //await Page.ClickAsync("#login");
  // oder Suche über Label bzw. Name
  await Page.GetByLabel("E-Mail-Adresse").FillAsync(anmeldename);
  await Page.GetByLabel("Kennwort").FillAsync(kennwort);
  await Page.Locator("button[name='login']").ClickAsync();

  // Nun sollten wir auf der Hauptseite sein, der Titel sollte aber gleich sein
  await Expect(Page).ToHaveURLAsync(new Regex("main"));
  await Expect(Page).ToHaveTitleAsync(new Regex("MiracleList"));

  // Der Anmeldename sollte auf dem Bildschirm dargestellt sein
  await Expect(Page.Locator("#LoggedInUser").Nth(0)).ToContainTextAsync(anmeldename);
  await Expect(Page.Locator("#TaskHeadline")).ToContainTextAsync("Aufgaben");
  await Page.ScreenshotAsync(new() { Path = "NachLogin.png" });
 }

 [TestMethod]
 public async Task CategoryListCSSClassTest()
 {

  await Login();

  #region Prüfe korrektes Rendern der Kategorieliste
  // Wähle das <ol>-Element aus
  var col1List = await Page.QuerySelectorAsync("#col1 ol");
  // Überprüfe, ob es das <ol>-Element gibt
  Assert.IsNotNull(col1List);

  // Prüfe, ob alle LI-Elemente diese CSS-Klasse haben: list-group-item
  var col1List2 = Page.Locator("#col1 ol li");
  var lis = await col1List2.ElementHandlesAsync();
  foreach (IElementHandle li in lis)
  {
   var cssclass = await li.GetAttributeAsync("class");
   Assert.StartsWith("list-group-item", cssclass);
  }

  // Oder alte Variante - 1 bis n-1 sind <li> Elemente (Letztes Element ist <input>)
  // Zugriff auf die Children war leider umständlich in Playwright vor v1.36, siehe auch https://github.com/microsoft/playwright/issues/17703 und https://github.com/microsoft/playwright/issues/4845
  await PlaywrightUtil.VerifyChildren(col1List, "li", 1);
  Assert.AreEqual("input", await PlaywrightUtil.GetLastChildTag(col1List));

  #endregion
 }

 [TestMethod]
 public async Task AufgabenAnlegenUndLoeschen()
 {
  await Login();

  #region Kategorien anlegen
  int anzKategorienVorher = (await Page.Locator("#categoryCount").InnerTextAsync()).ToInt32();
  for (int i = 1; i <= anzahlKategorien; i++)
  {
   await Page.GetByPlaceholder("Neue Kategorie...").FillAsync($"Testkategorie {i}");
   await Page.GetByPlaceholder("Neue Kategorie...").PressAsync("Enter");
   await Expect(Page.Locator("#categoryCount")).ToHaveTextAsync((anzKategorienVorher + i).ToString());
   // In der neuen Kategorie gibt es erstmal keine Aufgaben
   await Expect(Page.Locator("#taskCount")).ToHaveTextAsync("0");
  }
  await Page.ScreenshotAsync(new() { Path = "NachDemAnlegenDerKategorien.png" });
  #endregion

  #region Aufgaben anlegen
  for (int i = 1; i <= anzahlAufgaben; i++)
  {
   await Expect(Page.Locator("#taskCount")).ToHaveTextAsync((i - 1).ToString());
   await Page.GetByPlaceholder("Neue Aufgabe...").FillAsync("Testaufgabe #" + i);
   await Page.GetByPlaceholder("Neue Aufgabe...").PressAsync("Enter");
   await Expect(Page.Locator("#taskCount")).ToHaveTextAsync(i.ToString());
  }
  await Page.ScreenshotAsync(new() { Path = "NachDemAnlegenDerAufgabe.png" });
  #endregion

  #region Erste drei Aufgaben abharken
  var list = Page.Locator("#col2 ol li input");
  await list.Nth(2).CheckAsync();
  await list.Nth(1).CheckAsync();
  await list.Nth(0).CheckAsync();

  await Expect(Page.Locator("#col2 ol li input:checked")).ToHaveCountAsync(3);

  var inputs = await list.ElementHandlesAsync();
  foreach (IElementHandle input in inputs.Take(3))
  {
   bool isChecked = await input.IsCheckedAsync();
   Assert.IsTrue(isChecked, "Input isChecked " + await input.GetAttributeAsync("ID"));

   // ODER per Expect().ToBeCheckedAsync():
   // Aber leider kann man bei Expect kein IElementHandle angeben, daher Umweg über Locator
   var locator = Page.Locator($"#{(await input.GetAttributeAsync("id"))}");
   await Assertions.Expect(locator).ToBeCheckedAsync();
  }

  // oder:
  //for (int i = 0; i < 3; i++)
  //{
  // await Expect(Page.Locator("#col2 ol li input").Nth(i)).ToBeCheckedAsync();
  //}
  await Page.ScreenshotAsync(new() { Path = "NachDemAbharken.png" });
  #endregion

  #region Alle Aufgaben löschen: 5x jeweils die oberste Aufgabe löschen
  for (int i = 0; i < anzahlAufgaben; i++)
  {
   await Page.Locator("#col2 #Remove").Nth(0).ClickAsync();
   await Page.GetByRole(AriaRole.Button, new() { Name = "Yes" }).ClickAsync();
   await Expect(Page.Locator("#taskCount")).ToHaveTextAsync((anzahlAufgaben - i - 1).ToString());
  }
  await Expect(Page.Locator("#taskCount")).ToHaveTextAsync("0");
  await Page.ScreenshotAsync(new() { Path = "NachDemLoeschen.png" });
  #endregion

  await Page.GetByPlaceholder("Neue Kategorie...").FillAsync("Leere Testkategorie");
  await Page.GetByPlaceholder("Neue Kategorie...").PressAsync("Enter");
  var neueKategorie = Page.Locator("#col1 li").Filter(new() { HasText = "Leere Testkategorie" });
  await Expect(neueKategorie).ToBeVisibleAsync();
  await neueKategorie.Locator("#Remove").ClickAsync();
  await Page.GetByRole(AriaRole.Button, new() { Name = "No", Exact = true }).ClickAsync();
  await Expect(Page.Locator("#confirmModal")).ToBeHiddenAsync();
  await Expect(neueKategorie).ToBeVisibleAsync();
  await neueKategorie.Locator("#Remove").ClickAsync();
  await Page.Locator("#confirmModal [aria-label='Close']").ClickAsync();
  await Expect(Page.Locator("#confirmModal")).ToBeHiddenAsync();
  await Expect(neueKategorie).ToBeVisibleAsync();
  await neueKategorie.Locator("#Remove").ClickAsync();
  await Page.GetByRole(AriaRole.Button, new() { Name = "Yes", Exact = true }).ClickAsync();
  await Expect(neueKategorie).ToHaveCountAsync(0);
 }

 [TestMethod]
 public async Task AufgabenBearbeitenInklusiveUnteraufgaben()
 {
  string aufgabenTitel = "Testaufgabe " + Guid.NewGuid();

  await Login();

  // Counter vorher merken
  var count = (await Page.Locator("#taskCount").InnerTextAsync()).ToInt32();

  // Neue Aufgabe anlegen
  await Page.GetByPlaceholder("Neue Aufgabe...").ClickAsync();
  await Page.GetByPlaceholder("Neue Aufgabe...").FillAsync(aufgabenTitel);
  await Page.GetByPlaceholder("Neue Aufgabe...").PressAsync("Enter");
  await Expect(Page.Locator("#taskCount")).ToHaveTextAsync((count + 1).ToString());

  // Neue Aufgabe zur aktiven Aufgabe machen
  await Page.GetByText(aufgabenTitel).ClickAsync();

  #region Testaufgabe ändern und speichern
  aufgabenTitel += " geändert";
  await Page.GetByLabel("Wichtigkeit").SelectOptionAsync(new[] { "A" });
  await Page.Locator("#taskeffort").FillAsync("2.5");
  await Page.Locator("#taskdue").FillAsync(DateTime.Now.ToString("yyyy-MM-dd"));

  var inputNeueAufgabe = Page.GetByPlaceholder("Neue Unteraufgabe...");
  for (int i = 1; i <= 3; i++)
  {
   string unteraufgabe = $"Unteraufgabe {i}";
   await inputNeueAufgabe.FillAsync(unteraufgabe);
   await inputNeueAufgabe.PressAsync("Tab");
   await Expect(Page.GetByText(unteraufgabe, new() { Exact = true })).ToBeVisibleAsync();
  }

  await Page.GetByLabel("Notizen").FillAsync("Eine Notiz zur Testaufgabe");
  await Page.GetByLabel("Titel").FillAsync(aufgabenTitel);

  await Page.GetByRole(AriaRole.Button, new() { Name = "Speichern" }).ClickAsync();
  await Expect(Page.Locator("#col3")).ToBeHiddenAsync();
  #endregion

  await Page.Locator("#col1 li").Filter(new() { HasText = "Beruf" }).ClickAsync();
  await Page.Locator("#col1 li").Filter(new() { HasText = "Über die App" }).ClickAsync();
  await Expect(Page.GetByText(aufgabenTitel)).ToHaveTextAsync(aufgabenTitel);

  // Suche eine CSS-Klasse list-group-item, die einen Text beinhaltet. Suche in dem list-group-item die Klasse badge
  await Expect(Page.Locator(".list-group-item").Filter(new() { Has = Page.GetByText(aufgabenTitel) }).Locator(".badge")).ToHaveTextAsync("A");
  await Page.GetByText(aufgabenTitel, new() { Exact = true }).ClickAsync();
  for (int i = 1; i <= 3; i++)
   await Expect(Page.GetByText($"Unteraufgabe {i}", new() { Exact = true })).ToBeVisibleAsync();
  await Expect(Page.GetByLabel("Notizen")).ToHaveValueAsync("Eine Notiz zur Testaufgabe");

  await Page.ScreenshotAsync();
 }

 /// <summary>
 /// Test wurde mit Testgenerator
 /// bin/Debug/net11.0/playwright.ps1 codegen miraclelist-bu.azurewebsites.net
 /// erzeugt und dann angepasst
 /// </summary>
 /// <returns></returns>
 [TestMethod]
 public async Task AufgabeBearbeitenUndLoeschen()
 {
  string TaskName = Guid.NewGuid().ToString();

  await Login();
  await Page.GetByRole(AriaRole.Textbox, new() { Name = "Neue Aufgabe..." }).ClickAsync();
  await Page.GetByRole(AriaRole.Textbox, new() { Name = "Neue Aufgabe..." }).FillAsync(TaskName);
  await Page.GetByRole(AriaRole.Textbox, new() { Name = "Neue Aufgabe..." }).PressAsync("Enter");
  await Expect(Page.GetByText(TaskName)).ToBeVisibleAsync();

  await Page.GetByText(TaskName).ClickAsync();
  await Expect(Page.Locator("body")).ToContainTextAsync("Bearbeiten der Aufgabe");
  await Page.GetByLabel("Wichtigkeit").SelectOptionAsync(new[] { "A" });
  await Page.GetByRole(AriaRole.Button, new() { Name = " Speichern" }).ClickAsync();
  await Expect(Page.Locator("#TaskSet")).ToContainTextAsync("A");
  await Page.GetByText(TaskName).ClickAsync(new()
  {
   Button = MouseButton.Right,
  });
  await Page.GetByText("Aufgabe löschen").ClickAsync();
  await Expect(Page.GetByText("Remove this Task?")).ToBeVisibleAsync();
  await Page.GetByRole(AriaRole.Button, new() { Name = "Yes" }).ClickAsync();

  // Manuell, da Test von Testgenerator nicht funktioniert hat
  // Warten bis es unterhalb von <ol id="TaskSet" kein Element mehr mit dem Text gibt
  var taskSet = Page.Locator("#TaskSet");
  await Expect(taskSet.GetByText(TaskName)).ToHaveCountAsync(0);
 }
}