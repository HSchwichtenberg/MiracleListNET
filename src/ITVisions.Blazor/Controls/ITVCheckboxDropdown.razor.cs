using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace ITVisions.Blazor.Controls;

/// <summary>
/// Drop-Down-Steuerelement mit Checkboxen. Nimmt eine Liste von Zeichenketten zur Auswahl entgegen
/// und meldet nach jeder Änderung die gewählten Zeichenketten über <see cref="SelectionChanged"/>.
/// Zugeklappt zeigt es den Platzhalter (wenn nichts gewählt ist) oder die ersten gewählten Einträge gefolgt von "...".
/// Unterstützt auch @bind-SelectedItems.
/// </summary>
public partial class ITVCheckboxDropdown
{
 [Parameter]
 public List<string> Items { get; set; } = new();
 [Parameter]
 public List<string> SelectedItems { get; set; } = new();
 [Parameter]
 public EventCallback<List<string>> SelectedItemsChanged { get; set; }
 [Parameter]
 public EventCallback<List<string>> SelectionChanged { get; set; }
 [Parameter]
 public string Placeholder { get; set; } = "Filter wählen...";
 [Parameter]
 public int MaxDisplayItems { get; set; } = 2;
 [Parameter]
 public string EmptyText { get; set; } = "Keine Einträge vorhanden";
 [Parameter]
 public bool ShowClearAll { get; set; } = true;
 [Parameter]
 public string AriaLabel { get; set; } = "Filter auswählen";
 [Parameter]
 public string CssClass { get; set; } = "";
 // Feste Breite (CSS-Wert, z.B. "15rem"); leer = Breite nach Inhalt
 [Parameter]
 public string Width { get; set; } = "";

 bool IsOpen;

 string DisplayText
 {
  get
  {
   // Reihenfolge wie in Items, damit die Anzeige stabil ist
   var selected = Items?.Where(IsSelected).ToList() ?? new List<string>();
   if (selected.Count == 0) return Placeholder;
   var max = Math.Max(1, MaxDisplayItems);
   var text = string.Join(", ", selected.Take(max));
   return selected.Count > max ? text + ", ..." : text;
  }
 }

 /// <summary>
 /// Prüft, ob ein Eintrag gewählt ist.
 /// </summary>
 bool IsSelected(string item) => SelectedItems != null && SelectedItems.Contains(item);

 /// <summary>
 /// Klappt das Drop-Down auf bzw. zu.
 /// </summary>
 void Toggle() => IsOpen = !IsOpen;

 /// <summary>
 /// Klappt das Drop-Down zu.
 /// </summary>
 void Close() => IsOpen = false;

 /// <summary>
 /// Schließt das Drop-Down bei Escape.
 /// </summary>
 void OnKeyDown(KeyboardEventArgs e)
 {
  if (e.Key == "Escape") Close();
 }

 /// <summary>
 /// Setzt oder entfernt einen Eintrag in der Auswahl und meldet die neue Auswahl.
 /// </summary>
 async Task ToggleItem(string item, bool isChecked)
 {
  var newSelection = new List<string>(SelectedItems ?? new List<string>());
  if (isChecked && !newSelection.Contains(item)) newSelection.Add(item);
  if (!isChecked) newSelection.Remove(item);
  await SetSelection(newSelection);
 }

 /// <summary>
 /// Hebt die gesamte Auswahl auf.
 /// </summary>
 async Task ClearAll() => await SetSelection(new List<string>());

 /// <summary>
 /// Übernimmt die neue Auswahl und löst die Ereignisse aus.
 /// </summary>
 async Task SetSelection(List<string> newSelection)
 {
  SelectedItems = newSelection;
  await SelectedItemsChanged.InvokeAsync(newSelection);
  await SelectionChanged.InvokeAsync(newSelection);
 }
}
