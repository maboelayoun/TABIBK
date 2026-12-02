"use strict";

const dialogOpeners = new WeakMap();

document.addEventListener("click", (event) => {
    const opener = event.target.closest("[data-dialog-open]");
    if (opener) {
        const dialog = document.getElementById(opener.dataset.dialogOpen);
        if (!(dialog instanceof HTMLDialogElement) || dialog.open) {
            return;
        }

        const previous = opener.closest("dialog[open]");
        const returnFocus = previous ? dialogOpeners.get(previous) : opener;
        previous?.close();
        dialogOpeners.set(dialog, returnFocus);
        dialog.dispatchEvent(new CustomEvent("dialog:opening", { detail: { opener } }));
        dialog.showModal();
        return;
    }

    const closeButton = event.target.closest("[data-dialog-close]");
    closeButton?.closest("dialog")?.close();
});

for (const dialog of document.querySelectorAll("dialog.site-dialog")) {
    dialog.addEventListener("close", () => {
        if (document.querySelector("dialog[open]")) {
            return;
        }

        const opener = dialogOpeners.get(dialog);
        if (opener?.getClientRects().length) {
            opener.focus({ preventScroll: true });
        } else {
            opener?.closest("[data-navbar]")?.querySelector("[data-nav-toggle]")?.focus();
        }
    });
}
