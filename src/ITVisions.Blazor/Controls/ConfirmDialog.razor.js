 // DEMO: JS-Interop komplex mit JS Isolation und Callback (JS)
// Modaler Bestätigungsdialog mit Bootstrap (Skript wird nachgeladen )
export function confirmBootstrap(dotnetObj, callbackMethodName, id, text, log = false) {
 if (log) console.log("confirmBootstrap", dotnetObj, callbackMethodName, id, text);
 // Setze Text
 $("#confirmModalText").html(text);
 return new Promise((resolve, reject) => {
  const modal = $("#confirmModal");
  const buttons = $("#confirmModalText-btn-yes, #confirmModalText-btn-no");
  let answered = false;
  buttons.one("click.confirmBootstrap", function () {
   answered = true;
   buttons.off(".confirmBootstrap");
   const result = this.id === "confirmModalText-btn-yes";
   if (log) console.log(this.id, id);
   modal.modal('hide');
   dotnetObj.invokeMethodAsync(callbackMethodName, id, result).then(resolve, reject);
  });
  modal.one("hidden.bs.modal.confirmBootstrap", function () {
   buttons.off(".confirmBootstrap");
   if (!answered) resolve();
  });
  modal.modal();
 });
}

// nicht mehr verwendet
//export function confirmWithLog(text, log = false) {
// if (log) console.log("confirm: " + text);
// var e = confirm(text);
// if (log) console.log("confirm: " + text + "=" + e);
// return e;
//}