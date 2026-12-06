 // DEMO: JS-Interop komplex mit JS Isolation und Callback (JS)
// Modaler Bestätigungsdialog mit Bootstrap (Skript wird nachgeladen )
export function confirmBootstrap(dotnetObj, callbackMethodName, id, text, log = false) {
 if (log) console.log("confirmBootstrap", dotnetObj, callbackMethodName, id, text);
 // Setze Text
 $("#confirmModalText").html(text);
 function bindConfirmation(selector, result, logLabel) {
  $(selector).on("click", function () {
   if (log) console.log(logLabel, id);
   $("#confirmModal").modal('hide');
   dotnetObj.invokeMethodAsync(callbackMethodName, id, result);
   $("#confirmModalText-btn-yes").off();
   $("#confirmModalText-btn-no").off();
  });
 }
 bindConfirmation("#confirmModalText-btn-yes", true, "#confirmModalText-btn-si");
 bindConfirmation("#confirmModalText-btn-no", false, "#confirmModalText-btn-no");
 // Zeige Dialog
 $("#confirmModal").modal();
}

// nicht mehr verwendet
//export function confirmWithLog(text, log = false) {
// if (log) console.log("confirm: " + text);
// var e = confirm(text);
// if (log) console.log("confirm: " + text + "=" + e);
// return e;
//}